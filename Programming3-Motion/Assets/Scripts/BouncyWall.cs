using UnityEngine;

public class BouncyWall : MonoBehaviour
{
    [Tooltip("How strong the player is pushed away.")]
    public float bounceForce = 10f;

    [Tooltip("Minimum time in seconds between bounces.")]
    public float bounceCooldown = 1f;

    private float cooldownTimer = 0f;

    private void Update()
    {
        // Reduce cooldown timer over time
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Only trigger if cooldown has expired
        if (cooldownTimer > 0f)
            return;

        // Check if the object colliding has a Rigidbody2D and tag "Player"
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();

            if (playerRb != null)
            {
                // Calculate direction from wall to player and normalize
                Vector2 bounceDirection = (collision.transform.position - transform.position).normalized;

                // Apply bounce force in that direction
                playerRb.linearVelocity = new Vector2(0, playerRb.linearVelocity.y); // Optional: reset horizontal velocity before bounce
                playerRb.AddForce(bounceDirection * bounceForce, ForceMode2D.Impulse);

                // Start cooldown
                cooldownTimer = bounceCooldown;
            }
        }
    }
}
