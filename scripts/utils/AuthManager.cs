using SpacetimeDB;
using SpacetimeDB.Types;
using System;
using System.Text;
using System.Net;
using Godot;
using Duende.IdentityModel.OidcClient;
using System.Threading.Tasks;
using Duende.IdentityModel.OidcClient.Browser;
using System.Threading;
using Xamarin.Essentials;

namespace utils;

public partial class AuthManager : Node
{
    // Signals
    [Signal]
    public delegate void ConnectedEventHandler();
    [Signal]
    public delegate void DisconnectedEventHandler(string e);

    public static AuthManager Instance => _instance.Value;
    public Identity? Identity { get; private set; }
    public DbConnection? Connection { get; private set; }

    private static readonly Lazy<AuthManager> _instance = new(() => new AuthManager());

    private AuthManager() { }

    private string? authToken = null;
    private int retryCount = 0;
    private const int MaxRetries = 5;
    private const string RedirectUri = "http://127.0.0.1:5000/";

    public async Task AuthenticateWithAppleAsync()
    {
        await Task.Run(() => { });
    }

    public async Task AuthenticateWithGoogleAsync()
    {
        var options = new OidcClientOptions
        {
            Authority = "https://accounts.google.com",
            ClientId = "YOUR_CLIENT_ID.apps.googleusercontent.com",
            RedirectUri = "com.googleusercontent.apps.YOUR_CLIENT_ID:/oauth2redirect",
            Scope = "openid profile email",
            Browser = new OSBrowser()
        };

        await ConnectWithOidcAsync("Google", options);
    }

    public async Task AuthenticateWithFacebookAsync()
    {
        await Task.Run(() => { });
    }

    public async Task ReconnectAsync()
    {
        var token = authToken;
        if (string.IsNullOrEmpty(token))
            token = await MobileAuthToken.GetTokenAsync();

        Connect(token);
    }

    // Callbacks
    private void OnConnected(DbConnection conn, Identity identity, string authToken)
    {
        GD.Print($"Successfully connected to SpacetimeDB with identity: {identity.ToString}");

        Identity = identity;

        _ = MobileAuthToken.SaveTokenAsync(authToken);

        EmitSignal(nameof(Connected));

        var queries = BuildQueries(identity);
        conn.SubscriptionBuilder()
        .OnApplied(ctx => HandleSubscriptionApplied(conn, identity))
        .OnError((subCtx, error) => GD.Print($"Subscription Error: {error}"))
        .Subscribe(queries);
    }

    private void OnConnectError(Exception e)
    {
        GD.PrintErr($"Connection error: {e.Message}");

        if (retryCount < MaxRetries)
        {
            retryCount++;
            _ = ReconnectAsync();
        }
        else
        {
            FailConnection("Failed to connect after multiple attempts");
        }
    }

    private void OnDisconnected(DbConnection conn, Exception? e)
    {
        if (e != null)
            EmitSignal(nameof(Disconnected), e.Message);
    }


    // Helper Functions
    private void Connect(string? authToken)
    {
        var config = AppConfig.Instance.Value;

        Connection = DbConnection.Builder()
            .WithUri(config.Host)
            .WithModuleName(config.Server)
            .WithToken(authToken)
            .OnConnect(OnConnected)
            .OnConnectError(OnConnectError)
            .OnDisconnect(OnDisconnected)
            .Build();
    }

    private void FailConnection(string reason)
    {
        EmitSignal(nameof(Disconnected), reason);
    }

    private async Task ConnectWithOidcAsync(string provider, OidcClientOptions options)
    {
        options.RedirectUri = PlatformUtils.IsMobile
            ? ""
            : "http://127.0.0.1:5000/";

        var loginResult = await new OidcClient(options).LoginAsync();

        if (loginResult.IsError)
        {
            FailConnection($"OIDC Login error: {loginResult.Error}");
            return;
        }

        var token = loginResult.IdentityToken;
        if (string.IsNullOrEmpty(token))
        {
            FailConnection("Authentication succeeded but returned an empty token.");
            return;
        }

        Connect(token);
    }

    private static void HandleSubscriptionApplied(DbConnection conn, Identity identity)
    {
        GD.Print("SDK client cahe initialized");
        if (conn.Db.Teams.Identity.Find(identity) is null)
        {
            conn.Reducers.RequestTeam();
        }
    }

    private static string[] BuildQueries(Identity identity) => [
        $"SELECT * FROM users WHERE identity = 0x{identity}",
        $"SELECT * FROM teams WHERE identity = 0x{identity}"
    ];
}

public class OSBrowser : IBrowser
{
    public async Task<BrowserResult> InvokeAsync(BrowserOptions options, CancellationToken cancellationToken = default)
    {
        try
        {
            if (PlatformUtils.IsMobile)
                return await LaunchMobileBrowserAsync(options);

            return await LaunchDesktopBrowserAsync(options);
        }
        catch (TaskCanceledException)
        {
            return new BrowserResult { ResultType = BrowserResultType.UserCancel };
        }
        catch (Exception ex)
        {
            return new BrowserResult
            {
                ResultType = BrowserResultType.UnknownError,
                Error = ex.Message
            };
        }
    }

    private static async Task<BrowserResult> LaunchMobileBrowserAsync(BrowserOptions options)
    {
        var authResult = await WebAuthenticator.AuthenticateAsync(
            new Uri(options.StartUrl),
            new Uri(options.EndUrl)
        );

        return new BrowserResult
        {
            Response = authResult.Properties["code"],
            ResultType = BrowserResultType.Success
        };
    }

    private static async Task<BrowserResult> LaunchDesktopBrowserAsync(BrowserOptions options)
    {
        using var listener = new HttpListener();
        listener.Prefixes.Add("http://127.0.0.1:5000/");
        listener.Start();

        await Browser.OpenAsync(options.StartUrl, BrowserLaunchMode.SystemPreferred);

        var context = await listener.GetContextAsync();
        var query = context.Request.QueryString;

        var responseHtml = "<html><body>You can close this window now.</body></html>";
        var buffer = Encoding.UTF8.GetBytes(responseHtml);
        await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
        context.Response.OutputStream.Close();

        listener.Stop();

        var code = query["code"];
        if (string.IsNullOrEmpty(code))
            return new BrowserResult { ResultType = BrowserResultType.UnknownError, Error = "No code received" };

        return new BrowserResult
        {
            Response = code,
            ResultType = BrowserResultType.Success
        };
    }
}


public static class MobileAuthToken
{
    private static readonly string TOKEN_KEY = "superball_user_token";

    public static async Task<string?> GetTokenAsync()
    {
        try
        {
            return await SecureStorage.GetAsync(TOKEN_KEY);
        }
        catch (Exception ex)
        {
            GD.PrintErr($"Error retrieving token from secure storage: {ex.Message}");
            return null;
        }
    }

    public static async Task SaveTokenAsync(string token)
    {
        try
        {
            await SecureStorage.SetAsync(TOKEN_KEY, token);
        }
        catch (Exception ex)
        {
            GD.PrintErr($"Error saving token to secure storage: {ex.Message}");
        }
    }

    public static bool HasSavedToken()
    {
        return SecureStorage.GetAsync(TOKEN_KEY).Result != null;
    }
}

public static class PlatformUtils
{
    public static readonly bool IsMobile;
    public static readonly bool IsDesktop;

    static PlatformUtils()
    {
        var os = OS.GetName();
        IsMobile = os == "Android" || os == "iOS";
        IsDesktop = !IsMobile;
    }
}
