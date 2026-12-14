
using UnityEngine;

public class BouncyWall : MonoBehaviour
{
    public float bounceSpeed = 5f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the object touching the wall is the player
        PlayerController player = collision.collider.GetComponentInParent<PlayerController>();

        if (player == null)
        {
            return;
        }

        // Get the player's Rigidbody2D
        Rigidbody2D playerRB = player.GetComponent<Rigidbody2D>();

        // Determine which side of the wall the player is on
        float direction = Mathf.Sign(playerRB.position.x - transform.position.x);

        // Get the player's current velocity
        Vector2 currentVelocity = playerRB.linearVelocity;

        // Push the player away from the wall
        currentVelocity.x = direction * bounceSpeed;

        // Apply the new velocity
        playerRB.linearVelocity = currentVelocity;
    }
}
