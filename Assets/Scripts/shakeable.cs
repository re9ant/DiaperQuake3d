using UnityEngine;

public class Shakeable : MonoBehaviour
{
    [SerializeField] private Vector3 shakeAmount = new Vector3(0.1f, 0.1f, 0f);

    private Vector3 originalPosition;

    private void Start()
    {
        originalPosition = transform.localPosition;
    }

    private void Update()
    {
        transform.localPosition = new Vector3(
            originalPosition.x + Random.Range(-shakeAmount.x, shakeAmount.x),
            originalPosition.y + Random.Range(-shakeAmount.y, shakeAmount.y),
            originalPosition.z + Random.Range(-shakeAmount.z, shakeAmount.z)
        );
    }
}
