using Unity.Netcode;
using UnityEngine;

public enum PickupType
{
    Resource,
    Shield,
    Speed
}

public class Pickup : NetworkBehaviour
{
    [SerializeField] private PickupType type;
    [SerializeField] private int scoreValue = 50;
    [SerializeField] private float duration = 5f;
    [SerializeField] private float speedMultiplier = 1.5f;

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

        PlayerState player = other.GetComponent<PlayerState>();
        if (player != null)
        {
            ApplyEffect(player);
            GetComponent<NetworkObject>().Despawn();
        }
    }

    private void ApplyEffect(PlayerState player)
    {
        switch (type)
        {
            case PickupType.Resource:
                ScoreManager.Instance.AddResourceScore(player.OwnerClientId, scoreValue);
                break;
            case PickupType.Shield:
                player.ActivateShield(duration);
                break;
            case PickupType.Speed:
                player.GetComponent<PlayerController>().SetSpeedBoost(speedMultiplier, duration);
                break;
        }
    }
}
