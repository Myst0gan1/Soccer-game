using Godot;
using utils;

public partial class AuthUi : Control
{
    private readonly AuthManager authManager = AuthManager.Instance;




    public override void _Ready()
    {
        authManager.Connected += OnConnected;
    }

    public override void _ExitTree()
    {
        authManager.Connected -= OnConnected;
    }

    public void AuthenticateWithGoogle()
    {
        _ = authManager.AuthenticateWithGoogleAsync();

    }

    public void AuthenticateWithApple()
    {
        _ = authManager.AuthenticateWithAppleAsync();
    }

    public void AuthenticateWithFacebook()
    {
        _ = authManager.AuthenticateWithFacebookAsync();
    }

    private void OnConnected()
    {

    }

}
