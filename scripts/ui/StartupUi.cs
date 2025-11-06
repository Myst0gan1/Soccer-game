using Godot;
using utils;

public partial class StartupUi : Control
{
    private readonly AuthManager authManager = AuthManager.Instance;

    public override void _Ready()
    {
        authManager.Connected += OnConnected;

        if (MobileAuthToken.HasSavedToken())
        {
            _ = authManager.ReconnectAsync();
        }
    }

    public override void _ExitTree()
    {
        authManager.Connected -= OnConnected;
    }

    private void OnConnected()
    {
        AppState.ChangeScene(Scenes.MainMenu);
    }
}
