using System.Collections.Generic;
using Godot;

public class ResistanceController : Node {
    private Player _currentLeader = null;
    private readonly List<Player> _players = new List<Player>();


    public void RegisterPlayer(Player player) {
        if (player == null || _players.Contains(player)) return;
        _players.Add(player);        
        player.Connect(nameof(Player.Died), this, nameof(OnPlayerDead));

        if (_currentLeader == null && player.IsAlive && player.IsPlayable) SetNewLeader(player);
    }
    public void UnregisterPlayer(Player player) {
        if (player == null) return;
        
        if (player.IsConnected(nameof(Player.Died), this, nameof(OnPlayerDead)))
            player.Disconnect(nameof(Player.Died), this, nameof(OnPlayerDead));

        _players.Remove(player);

        if (_currentLeader == player) OnPlayerDead(player);
    }
    private void OnPlayerDead(Player deadPlayer) {
        if (deadPlayer == null || deadPlayer != _currentLeader) return;

        Player nextLeader = GetNewLeader();
        
        if (nextLeader == null) {
            _currentLeader = null;
            return;
            // TODO: Game over
        }
        SetNewLeader(nextLeader);
        
    }
    private Player GetNewLeader() {
        Player firstFound = null;
        
        foreach (Player player in _players) {
                if (player == null || !IsInstanceValid(player)) continue;
                if (player == _currentLeader || !player.IsAlive || !player.IsPlayable) continue;
                if (player.IsNextLeader) return player;
                firstFound ??= player;
        }
        return firstFound;
    }
    private void SetNewLeader(Player nextLeader) {
        if (nextLeader == null) return; // Se previous leader for null é o primeiro líder 
        if (_currentLeader != null) {
            if (!_currentLeader.IsLeader) {
                GD.Print("Expected previous leader is not the leader");
                return;
            }
        }
        if (nextLeader.IsLeader) {
            GD.Print("Expected next leader is already the leader");
            return;
        }
        if (!nextLeader.IsAlive || !nextLeader.IsPlayable) return;

        _currentLeader?.SetAsLeader(false);        
        _currentLeader = nextLeader;
        nextLeader.SetAsLeader(true);
    }
    
}