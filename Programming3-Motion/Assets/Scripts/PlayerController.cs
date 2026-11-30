using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }

    public Rigidbody2D playerRB;

    public float accelerationTime;
    public float decelerationTime;
    public float maxSpeed;

    public float groundCheckDistance;

    private float acceleration;
    private float deceleration;
    

    private FacingDirection lastFacingDirection = FacingDirection.right;

    // Start is called before the first frame update
    void Start()
    {
        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;
    }

    // Update is called once per frame
    void Update()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        Vector2 playerInput = new Vector2();
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            playerInput.x -= 1f;
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            playerInput.x += 1f;
        }
        MovementUpdate(playerInput);
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        Vector2 currentVelocity = playerRB.linearVelocity;

        if (playerInput.x != 0)
        {
            currentVelocity.x += playerInput.x * acceleration * Time.deltaTime;
        }
        else
        {
            //if player is not processing any input, we want to decelerate the player until they stop moving
            //We do this by subtracting the deceleration from the current velocity, but we need to make sure that we don't overshoot and go past 0
            //subtract the negative value ( to the negative direction) if the player is moving left, and subtract the positive value (to the positive direction) if the player is moving right
            float changeVelocity = Mathf.Sign(currentVelocity.x) * deceleration * Time.deltaTime;
            if (Mathf.Abs(changeVelocity) > Mathf.Abs(currentVelocity.x))
            {
                currentVelocity.x = 0;
            }
            else
            {
                //if the player is moving left, we want to subtract a negative value, which will increase the velocity towards 0
                currentVelocity.x -= changeVelocity;
            }
        }

        if (Mathf.Abs(currentVelocity.x) > maxSpeed)
        {
            currentVelocity.x = maxSpeed * Mathf.Sign(currentVelocity.x);

            //Mathf.Clamp(-maxSpeed, maxSpeed, );
        }

        playerRB.linearVelocity = currentVelocity;


    }

    public bool IsWalking()
    {
        return playerRB.linearVelocity.x != 0;
    }
    public bool IsGrounded()
    {
        bool isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance);
        Debug.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance, Color.red);
        return isGrounded;
    }

    public FacingDirection GetFacingDirection()
    {
 if (playerRB.linearVelocity.x > 0)
        {
            lastFacingDirection = FacingDirection.right;
        
        }
        else if (playerRB.linearVelocity.x < 0)
        {
            lastFacingDirection = FacingDirection.left;

        }
        return lastFacingDirection;
    }
}


