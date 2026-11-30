using UnityEngine;

public class ObstacleDamage : MonoBehaviour
{
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private float hitCooldown = 1.0f;

    private float lastHitTime = -999f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && Time.time >= lastHitTime + hitCooldown)
        {
            Player player = other.GetComponent<Player>();
            if (player != null)
            {
                lastHitTime = Time.time;
                player.TakeDamage(damageAmount, null);
            }
        }
    }
}