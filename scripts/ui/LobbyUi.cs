using SpacetimeDB.Types;
using Godot;
using utils;
public partial class LobbyUi : Node
{
    private readonly AuthManager authManager = AuthManager.Instance;

    public override void _Ready()
    {
        authManager.Connected += OnConnected;

        if (authManager.Connection is { } conn)
            FindMatch(conn);
    }

    public override void _ExitTree()
    {
        authManager.Connected -= OnConnected;
    }

    private void OnConnected()
    {
        //
    }

    private static void FindMatch(DbConnection conn)
    {
        conn.Reducers.FindMatch();

        conn.Db.Users.OnUpdate += (ctx, oldUser, newUser) =>
        {
            if (newUser.Status == OnlineModeStatus.Matched)
            {
                AppState.ChangeScene(Scenes.Match);
            }
        };
    }
}
