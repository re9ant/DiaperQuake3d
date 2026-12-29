using UnityEngine;

public class IHitYou : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();

        if (player != null)
        {
            player.TakeHit(transform.position);
        }
    }
}
