using Unity.Netcode;
using UnityEngine;
using System.Collections;

public enum GameState
{
    Lobby,
    Playing,
    Podium,
    Waiting
}

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

    public NetworkVariable<GameState> currentState = new NetworkVariable<GameState>(GameState.Lobby);
    public NetworkVariable<float> gameTimer = new NetworkVariable<float>(600f); // 10 mins
    public NetworkVariable<float> waitingTimer = new NetworkVariable<float>(30f); // 30s entre partidas

    private void Awake()
    {
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            StartCoroutine(GameLoop());
        }
    }

    private IEnumerator GameLoop()
    {
        while (true)
        {
            // Estado Jugando
            currentState.Value = GameState.Playing;
            gameTimer.Value = 600f;
            while (gameTimer.Value > 0)
            {
                yield return new WaitForSeconds(1f);
                gameTimer.Value -= 1f;
            }

            // Estado Podio
            currentState.Value = GameState.Podium;
            yield return new WaitForSeconds(10f);

            // Estado Espera (Información Ambiental)
            currentState.Value = GameState.Waiting;
            waitingTimer.Value = 30f;
            while (waitingTimer.Value > 0)
            {
                yield return new WaitForSeconds(1f);
                waitingTimer.Value -= 1f;
            }
        }
    }
}
