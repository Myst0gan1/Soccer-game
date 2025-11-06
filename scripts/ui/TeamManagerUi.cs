using SpacetimeDB.Types;
using Godot;
using System;
using utils;

public partial class TeamManagerUi : Node
{
    private readonly AuthManager authManager = AuthManager.Instance;

    public override void _Ready()
    {
        if (authManager.Connection is { } conn)
            HandleSubscription(conn);
    }

    private static void HandleSubscription(DbConnection conn)
    {
        conn.SubscriptionBuilder()
            .OnApplied(SetTeamFormation)
            .OnError((_, err) => GD.Print($"Subscription error: {err}"))
            .Subscribe(["SELECT * FROM players WHERE team_id = 0x"]);
    }

    private static void SetTeamFormation(SubscriptionEventContext ctx)
    {
        Formation[] formations = [Formation.F442, Formation.F433, Formation.F532];
        Random rnd = new();
        int index = rnd.Next(formations.Length);

        ctx.Reducers.SetDefaultFormation(formations[index]);
    }
}
