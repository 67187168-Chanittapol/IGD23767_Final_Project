using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private Vector3 moveDirection = Vector3.right;
    [SerializeField] private float moveDistance = 6f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private bool faceMoveDirection = true;

    [Header("Damage Settings")]
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private float hitCooldown = 1.0f;

    private Vector3 startPos;
    private Vector3 previousPos;
    private float lastHitTime = -999f;

    private void Start()
    {
        startPos = transform.position;
        previousPos = startPos;
    }

    private void Update()
    {
        float offset = Mathf.PingPong(Time.time * moveSpeed, moveDistance) - (moveDistance * 0.5f);
        Vector3 newPos = startPos + moveDirection.normalized * offset;

        if (faceMoveDirection)
        {
            Vector3 velocity = newPos - previousPos;
            velocity.y = 0f;
            if (velocity.sqrMagnitude > 0.0001f)
            {
                transform.rotation = Quaternion.LookRotation(velocity.normalized);
            }
        }

        transform.position = newPos;
        previousPos = newPos;
    }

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