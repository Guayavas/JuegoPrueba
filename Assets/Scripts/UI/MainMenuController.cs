using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private GameObject shipSelectionPanel;
    [SerializeField] private GameObject sidePanel;

    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button openInfoButton;
    [SerializeField] private Button closeInfoButton;

    private void Start()
    {
        playButton.onClick.AddListener(OnPlayClicked);
        openInfoButton.onClick.AddListener(() => ShowPanel(infoPanel));
        closeInfoButton.onClick.AddListener(() => ShowPanel(mainPanel));

        ShowPanel(mainPanel);
        sidePanel.SetActive(true);
    }

    private void OnPlayClicked()
    {
        mainPanel.SetActive(false);
        shipSelectionPanel.SetActive(true);
    }

    private void ShowPanel(GameObject panelToShow)
    {
        mainPanel.SetActive(false);
        infoPanel.SetActive(false);
        panelToShow.SetActive(true);
    }

    public void OpenExternalLink(string url)
    {
        Application.OpenURL(url);
    }
}
