using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ScoreManager : NetworkBehaviour
{
    public static ScoreManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void AddKillScore(ulong clientId)
    {
        if (!IsServer) return;

        PlayerState player = GetPlayerState(clientId);
        if (player != null)
        {
            player.AddPoints(100); // 100 puntos por baja
        }
    }

    public void AddResourceScore(ulong clientId, int points)
    {
        if (!IsServer) return;

        PlayerState player = GetPlayerState(clientId);
        if (player != null)
        {
            player.AddPoints(points);
        }
    }

    private PlayerState GetPlayerState(ulong clientId)
    {
        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out var client))
        {
            return client.PlayerObject.GetComponent<PlayerState>();
        }
        return null;
    }

    public List<PlayerState> GetTopPlayers()
    {
        return FindObjectsOfType<PlayerState>()
            .OrderByDescending(p => p.score.Value)
            .Take(3)
            .ToList();
    }
}
