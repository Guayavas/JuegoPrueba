using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class EndGameUI : MonoBehaviour
{
    [Header("Podium")]
    [SerializeField] private GameObject podiumPanel;
    [SerializeField] private TextMeshProUGUI[] podiumTexts;

    [Header("Waiting Room")]
    [SerializeField] private GameObject waitingPanel;
    [SerializeField] private TextMeshProUGUI tipText;
    [SerializeField] private TextMeshProUGUI countdownText;

    private string[] environmentalTips = new string[]
    {
        "Reduce, reutiliza y recicla: Los tres pilares para salvar nuestro planeta.",
        "Ahorra agua: Cierra el grifo mientras te lavas los dientes.",
        "Planta un árbol: Ayuda a absorber el CO2 de la atmósfera.",
        "Usa menos plástico: Prefiere bolsas de tela y botellas reutilizables.",
        "Apaga las luces: Si no estás en la habitación, no necesitas luz.",
        "Protege los océanos: No tires basura en las playas ni ríos.",
        "La chatarra espacial también es basura: ¡Cuida tu órbita!",
        "Consume productos locales: Reduce la huella de carbono del transporte."
    };

    private void Update()
    {
        if (GameManager.Instance == null) return;

        GameState state = GameManager.Instance.currentState.Value;

        podiumPanel.SetActive(state == GameState.Podium);
        waitingPanel.SetActive(state == GameState.Waiting);

        if (state == GameState.Podium)
        {
            UpdatePodium();
        }
        else if (state == GameState.Waiting)
        {
            UpdateWaitingRoom();
        }
    }

    private void UpdatePodium()
    {
        var topPlayers = ScoreManager.Instance.GetTopPlayers();
        for (int i = 0; i < podiumTexts.Length; i++)
        {
            if (i < topPlayers.Count)
            {
                podiumTexts[i].text = $"{i + 1}. Jugador {topPlayers[i].OwnerClientId}: {topPlayers[i].score.Value}";
            }
            else
            {
                podiumTexts[i].text = $"{i + 1}. ---";
            }
        }
    }

    private void UpdateWaitingRoom()
    {
        float timer = GameManager.Instance.waitingTimer.Value;
        countdownText.text = $"Siguiente partida en: {Mathf.CeilToInt(timer)}s";

        // Cambiar consejo cada cierto tiempo o al entrar
        if (Mathf.CeilToInt(timer) % 10 == 0)
        {
            int index = Mathf.FloorToInt(Time.time / 10f) % environmentalTips.Length;
            tipText.text = environmentalTips[index];
        }
    }
}
