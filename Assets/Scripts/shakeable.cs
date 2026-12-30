
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Shakeable : MonoBehaviour
{
    [SerializeField] private Vector3 shakeAmount = new Vector3(0.1f, 0.1f, 0.1f);
    [SerializeField] private float shakeSpeed = 15f;
    [SerializeField] private float shakeForce = 10f;

    private Rigidbody rb;
    private float shakeTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        shakeTimer += Time.fixedDeltaTime * shakeSpeed;

        Vector3 shake = new Vector3(
            Mathf.Sin(shakeTimer) * shakeAmount.x,
            Mathf.Sin(shakeTimer * 2f) * shakeAmount.y,
            Mathf.Cos(shakeTimer) * shakeAmount.z
        );

        rb.AddForce(shake * shakeForce, ForceMode.Acceleration);
    }
}
