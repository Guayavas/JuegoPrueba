using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;

public class InGameHUD : MonoBehaviour
{
    [SerializeField] private Image shootCooldownFill;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;

    private PlayerShooting localPlayerShooting;
    private PlayerState localPlayerState;

    private void Update()
    {
        if (localPlayerShooting == null || localPlayerState == null)
        {
            FindLocalPlayer();
            return;
        }

        shootCooldownFill.fillAmount = localPlayerShooting.CooldownProgress;
        scoreText.text = $"Puntos: {localPlayerState.score.Value}";

        if (GameManager.Instance != null)
        {
            float t = GameManager.Instance.gameTimer.Value;
            timerText.text = string.Format("{0:0}:{1:00}", Mathf.FloorToInt(t / 60), Mathf.FloorToInt(t % 60));
        }
    }

    private void FindLocalPlayer()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.LocalClient != null)
        {
            var playerObj = NetworkManager.Singleton.LocalClient.PlayerObject;
            if (playerObj != null)
            {
                localPlayerShooting = playerObj.GetComponent<PlayerShooting>();
                localPlayerState = playerObj.GetComponent<PlayerState>();
            }
        }
    }
}
