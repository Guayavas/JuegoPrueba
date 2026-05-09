using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float baseMoveSpeed = 10f;
    [SerializeField] private float rotationSpeed = 720f;

    private NetworkVariable<float> currentMoveSpeed = new NetworkVariable<float>(10f);
    private Rigidbody rb;
    private Vector3 moveInput;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (!IsOwner) return;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        moveInput = new Vector3(moveX, 0, moveZ).normalized;

        if (moveInput != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveInput);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;

        rb.velocity = moveInput * currentMoveSpeed.Value;
    }

    public void SetSpeedBoost(float multiplier, float duration)
    {
        if (IsServer)
        {
            ApplySpeedBoostClientRpc(multiplier, duration);
        }
    }

    [ClientRpc]
    private void ApplySpeedBoostClientRpc(float multiplier, float duration)
    {
        StopCoroutine("SpeedBoostRoutine");
        StartCoroutine(SpeedBoostRoutine(multiplier, duration));
    }

    private System.Collections.IEnumerator SpeedBoostRoutine(float multiplier, float duration)
    {
        float originalSpeed = baseMoveSpeed;
        if (IsServer) currentMoveSpeed.Value = originalSpeed * multiplier;
        yield return new WaitForSeconds(duration);
        if (IsServer) currentMoveSpeed.Value = originalSpeed;
    }
}
