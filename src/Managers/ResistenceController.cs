using Godot;

public class ResistenceController : Node {
    public override void _Ready() {
        CallDeferred(nameof(Initialize));
    }
    private void Initialize() {
        ConnectPlayers();
        SetFirstLeader();
    }
    private void ConnectPlayers() {
        foreach (Node node in GetTree().GetNodesInGroup("Players"))
            if (node is Player player) {
                player.Connect(nameof(Player.Died), this, nameof(OnPlayerDead));
            }
    }
    private void OnPlayerDead(Player deadPlayer) {
        Player nextLeader = GetNewLeader(deadPlayer);
        if (nextLeader != null) {
            SetNewLeader(deadPlayer, nextLeader);
        }
    }
    private void SetFirstLeader() {
        SetNewLeader(null, GetNewLeader(null));
    }
    public Player GetNewLeader(Player currentLeader) {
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
    private void SetNewLeader(Player previousLeader, Player nextLeader) {
        if (nextLeader == null) return; // Se previous leader for null  é o primeiro líder 
        if (previousLeader != null) {
            if (!previousLeader.IsLeader) {
                GD.Print("Expected previous leader is not the leader");
                return;
            }
        }
        if (nextLeader.IsLeader) {
            GD.Print("Expected next leader is already the leader");
            return;
        }
        if (!nextLeader.IsAlive || !nextLeader.IsPlayable) return;

        previousLeader?.SetAsLeader(false);        
        nextLeader.SetAsLeader(true);
    }
}