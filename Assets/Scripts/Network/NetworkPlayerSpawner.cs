using Unity.Netcode;
using UnityEngine;

public class NetworkPlayerSpawner : NetworkBehaviour
{
    [SerializeField] private GameObject[] shipPrefabs;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        }
    }

    private void OnClientConnected(ulong clientId)
    {
        // En un escenario real, recibiríamos la selección del cliente.
        // Como simplificación, el cliente puede solicitar su spawn tras cargar la escena.
        Debug.Log($"Client {clientId} connected. Waiting for ship selection.");
    }

    [ServerRpc(RequireOwnership = false)]
    public void SpawnPlayerServerRpc(int shipIndex, ulong clientId)
    {
        if (shipIndex < 0 || shipIndex >= shipPrefabs.Length) shipIndex = 0;

        GameObject ship = Instantiate(shipPrefabs[shipIndex]);
        NetworkObject netObj = ship.GetComponent<NetworkObject>();
        ship.SetActive(true);
        netObj.SpawnAsPlayerObject(clientId, true);
    }
}
