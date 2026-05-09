using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks;

public class ShipSelectionController : MonoBehaviour
{
    [SerializeField] private TMP_InputField joinCodeInput;
    [SerializeField] private TextMeshProUGUI statusText;

    private int selectedShipIndex = 0;

    public void SelectShip(int index)
    {
        selectedShipIndex = index;
        // Visualmente resaltar la nave seleccionada
    }

    public async void HostGame()
    {
        statusText.text = "Creando partida...";
        string code = await RelayManager.Instance.CreateRelay();
        if (code != null)
        {
            statusText.text = "Código: " + code;
            // Guardar selección de nave para el spawn
            PlayerPrefs.SetInt("SelectedShip", selectedShipIndex);
        }
        else
        {
            statusText.text = "Error al crear partida";
        }
    }

    public async void JoinGame()
    {
        string code = joinCodeInput.text;
        if (string.IsNullOrEmpty(code)) return;

        statusText.text = "Uniéndose...";
        bool success = await RelayManager.Instance.JoinRelay(code);
        if (success)
        {
            PlayerPrefs.SetInt("SelectedShip", selectedShipIndex);
            // Esperar a estar conectados antes de pedir el spawn
            NetworkManager.Singleton.OnClientConnectedCallback += RequestSpawnOnConnect;
            gameObject.SetActive(false);
        }
        else
        {
            statusText.text = "Código inválido";
        }
    }

    private void RequestSpawnOnConnect(ulong clientId)
    {
        if (clientId == NetworkManager.Singleton.LocalClientId)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= RequestSpawnOnConnect;
            var spawner = FindObjectOfType<NetworkPlayerSpawner>();
            if (spawner != null)
            {
                spawner.SpawnPlayerServerRpc(selectedShipIndex, clientId);
            }
        }
    }
}
