using Unity.Netcode;
using UnityEngine;

public class Bullet : NetworkBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifeTime = 5f;
    private ulong ownerClientId;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            ownerClientId = OwnerClientId;
            Destroy(gameObject, lifeTime);
        }
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

        PlayerState target = other.GetComponent<PlayerState>();
        if (target != null)
        {
            // Evitar fuego amigo con uno mismo (opcional)
            if (target.OwnerClientId != ownerClientId)
            {
                target.TakeDamage(ownerClientId);
                DespawnBullet();
            }
        }
        else if (other.CompareTag("Obstacle"))
        {
            DespawnBullet();
        }
    }

    private void DespawnBullet()
    {
        GetComponent<NetworkObject>().Despawn();
    }
}
