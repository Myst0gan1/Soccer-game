using Godot;
using utils;

public partial class AppState : Node
{
    public static AppState Instance { get; private set; } = default!;

    private readonly AuthManager authManager = AuthManager.Instance;

    public override void _Ready()
    {
        if (Instance != null)
        {
            GD.PushError("Multiple AppState singletons detected");
            return;
        }

        Instance = this;

        authManager.Disconnected += OnDisconnected;

    }

    public override void _Process(double delta)
    {
        authManager.Connection?.FrameTick();
    }

    public override void _ExitTree()
    {
        authManager.Disconnected -= OnDisconnected;
    }

    public static Error ChangeScene(PackedScene scene)
    {
        if (Engine.Singleton.GetMainLoop() is SceneTree tree)
        {
            return tree.ChangeSceneToPacked(scene);
        }
        else
        {
            return Error.DoesNotExist;
        }
    }

    private void OnDisconnected(string e)
    {
        ChangeScene(Scenes.AuthFailurePopup);
    }
}

public static class Scenes
{
    public static PackedScene Lobby { get; } = GD.Load<PackedScene>("res://scenes/ui/lobby_ui.tscn");
    public static PackedScene Match { get; } = GD.Load<PackedScene>("res://scenes/game/core/match_client.tscn");
    public static PackedScene TeamManager { get; } = GD.Load<PackedScene>("res://scenes/game/core/team_manager.tscn");
    public static PackedScene Player { get; } = GD.Load<PackedScene>("res://scenes/game/gfx/player.tscn");
    public static PackedScene GameBall { get; } = GD.Load<PackedScene>("res://scenes/game/gfx/ball.tscn");
    public static PackedScene AuthFailurePopup { get; } = GD.Load<PackedScene>("");
    public static PackedScene MainMenu { get; } = GD.Load<PackedScene>("");
}
