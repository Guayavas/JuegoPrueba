using Unity.Netcode;
using UnityEngine;

public class PlayerState : NetworkBehaviour
{
    public NetworkVariable<int> score = new NetworkVariable<int>(0);
    public NetworkVariable<bool> hasShield = new NetworkVariable<bool>(false);

    [SerializeField] private GameObject shieldVisual;

    public override void OnNetworkSpawn()
    {
        hasShield.OnValueChanged += (oldVal, newVal) => {
            if (shieldVisual != null) shieldVisual.SetActive(newVal);
        };
    }

    public void AddPoints(int points)
    {
        if (IsServer)
        {
            score.Value += points;
        }
    }

    public void ActivateShield(float duration)
    {
        if (IsServer)
        {
            StopCoroutine("ShieldRoutine");
            StartCoroutine(ShieldRoutine(duration));
        }
    }

    private System.Collections.IEnumerator ShieldRoutine(float duration)
    {
        hasShield.Value = true;
        yield return new WaitForSeconds(duration);
        hasShield.Value = false;
    }

    public void TakeDamage(ulong attackerId)
    {
        if (!IsServer) return;

        if (hasShield.Value)
        {
            hasShield.Value = false;
            return;
        }

        // Si no hay escudo, el jugador muere (un solo disparo)
        Die(attackerId);
    }

    private void Die(ulong attackerId)
    {
        // Notificar al ScoreManager de la baja
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddKillScore(attackerId);
        }

        // Lógica de respawn o desactivación temporal
        // Usamos ClientRpc para desactivar visuales/física en lugar de SetActive(false) del objeto entero
        SetPlayerActiveClientRpc(false);

        if (IsServer)
        {
            StartCoroutine(RespawnRoutine(3f));
        }
    }

    private System.Collections.IEnumerator RespawnRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Posicionar en un lugar aleatorio
        Vector3 newPos = new Vector3(Random.Range(-20, 20), 0, Random.Range(-20, 20));
        transform.position = newPos;

        // Reactivar
        SetPlayerActiveClientRpc(true);
    }

    [ClientRpc]
    private void SetPlayerActiveClientRpc(bool active)
    {
        // Desactivar componentes visuales y colisiones en lugar del objeto completo
        // para que los scripts sigan ejecutándose (importante para el servidor)
        foreach (var renderer in GetComponentsInChildren<Renderer>()) renderer.enabled = active;
        foreach (var collider in GetComponentsInChildren<Collider>()) collider.enabled = active;

        var rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = !active;

        var pc = GetComponent<PlayerController>();
        if (pc != null) pc.enabled = active;
    }
}
