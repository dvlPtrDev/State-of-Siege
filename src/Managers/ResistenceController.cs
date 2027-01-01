using Godot;

public class ResistenceController : Node {
    public override void _Ready() {
        CallDeferred(nameof(ConnectPlayers));
    }
    private void ConnectPlayers() {
        foreach (Node node in GetTree().GetNodesInGroup("Players"))
            if (node is Player player) 
                player.Connect(nameof(Player.Died), this, nameof(OnPlayerDead));
    }
    private void OnPlayerDead(Player deadPlayer) {
        Player nextLeader = GetNewLeader(deadPlayer);
        if (nextLeader != null) {
            SetNewLeader(deadPlayer, nextLeader);
        }
    }
    public Player GetNewLeader(Player currentLeader) {
        if (currentLeader == null) return null;

        Player firstFound = null;
        
        foreach (Node node in GetTree().GetNodesInGroup("Players")) {
            if (node is Player player) {
                if (player == currentLeader || !player.IsAlive || !player.IsPlayable) continue;
                if (player.IsNextLeader) return player;
                firstFound ??= player;
            }
        }
        return firstFound;
    }
    public void SetNewLeader(Player previousLeader, Player nextLeader) {
        if (previousLeader == null || nextLeader == null) return; 
        if (!previousLeader.IsLeader || nextLeader.IsLeader) {
            GD.Print("Expected previous leader is not the leader or expected nex leader is the leader right now");
            return;
        }
        if (!nextLeader.IsAlive || !nextLeader.IsPlayable) return;
        previousLeader.SetAsLeader(false);        
        nextLeader.SetAsLeader(true);
    }
}