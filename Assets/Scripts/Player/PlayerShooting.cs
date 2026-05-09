using Unity.Netcode;
using UnityEngine;

public class PlayerShooting : NetworkBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float cooldownTime = 3f;

    private NetworkVariable<float> lastShotTime = new NetworkVariable<float>(-10f);

    public float CooldownProgress => Mathf.Clamp01((Time.time - lastShotTime.Value) / cooldownTime);
    public bool CanShoot => Time.time >= lastShotTime.Value + cooldownTime;

    private void Update()
    {
        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (CanShoot)
            {
                RequestFireServerRpc();
            }
        }
    }

    [ServerRpc]
    private void RequestFireServerRpc()
    {
        if (Time.time < lastShotTime.Value + cooldownTime) return;

        lastShotTime.Value = Time.time;
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bullet.GetComponent<NetworkObject>().Spawn();
        // El proyectil se encarga de su propio movimiento y colisión
    }
}
