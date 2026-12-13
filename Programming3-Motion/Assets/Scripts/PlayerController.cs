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

    public enum MoveState
    {
        idle, move, walk, jump
    }
    private MoveState currentMoveState = MoveState.idle;

 
    public float dashSpeed;
    private bool isDashing = false;
    private bool dashTriggered = false;
    public float dashDuration;
    private float timeDashing = 0f;

    public Rigidbody2D playerRB;

    public float accelerationTime;
    public float decelerationTime;
    public float maxSpeed;


    public float groundCheckDistance;

    public LayerMask groundMask;


    private float acceleration;
    private float deceleration;

    //Jump Task 1
    public float apexHeight;
    public float apexTime;

    private float jumpVelocity;
    private float jumpGravity;
    private bool isJumping = false;
    private bool jumpPressed = false;
    private float normalGravity;

    // Task 2 - Terminal Velocity
    public float terminalSpeed;

    // Task 3 - Coyote Time
    public float coyoteTime;

    //This is storing the last direction that the character has been facing
    private FacingDirection lastFacingDirection = FacingDirection.right;
    private Vector2 playerInput;

    //Charging Mechanic
    [Header("Charge Settings")]

    public float chargeSpeed = 12f;
    public float chargeDuration = 0.25f;

    private float chargeTimer = 0f;
    private float chargeDurationTimer = 0f;

    //Condition check
    private bool isCharging = false;
    private bool isChargeLaunching = false;
    private bool chargePressed = false;

    // Start is called before the first frame update
    void Start()
    {
        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;

        normalGravity = playerRB.gravityScale;

        jumpVelocity = (2f * apexHeight) / apexTime;
        jumpGravity = (-2f * apexHeight) / apexTime;
    }

    void FixedUpdate()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        playerInput = new Vector2();
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            playerInput.x -= 1f;
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            playerInput.x += 1f;
        }


        //the problem with this is that the playerInput is being set to 0,0 every frame, so if the player is holding down a key,
        //it will be overwritten by the next frame's input. This means that the player will only move for one frame and then stop. To fix this,
        //we need to check if the player is holding down a key and only set the playerInput to 0,0 if they are not holding down any keys.

        MovementUpdate(playerInput);
    }


    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            dashTriggered = true;
            isDashing = true;
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpPressed = true;
        }

        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            chargePressed = true;
        }

        if (Keyboard.current.leftShiftKey.wasReleasedThisFrame)
        {
            chargePressed = false;
        }

    }

    private void MovementUpdate(Vector2 playerInput)
    {

        Vector2 currentVelocity = playerRB.linearVelocity;

        //Charging Mechenic
        // Start charging
        if (chargePressed && !isChargeLaunching)
        {
            isCharging = true;
            chargeTimer = 0f;
        }

        // Increase charge time
        if (isCharging)
        {
            chargeTimer += Time.deltaTime;

            if (chargeTimer >= 3f)
            {
                chargeTimer = 3f;
            }
        }

        // Release the charge
        if (!chargePressed && isCharging)
        {
            isCharging = false;
            isChargeLaunching = true;
            chargeDurationTimer = 0f;
        }

        // Launch the player
        if (isChargeLaunching)
        {
            chargeDurationTimer += Time.deltaTime;

            float chargeAmount = chargeTimer / 3f;

            float launchSpeed = chargeSpeed * chargeAmount;

            float direction = playerInput.x;

            if (direction == 0)
            {
                direction = 1f;
            }

            currentVelocity.x = direction * launchSpeed;

            if (chargeDurationTimer >= chargeDuration)
            {
                isChargeLaunching = false;
            }
        }

        // Reset input flags
        chargePressed = false;


        // Check if the player is grounded
        if (IsGrounded())
        {
            coyoteTime = 0;
        }
        else
        {
            coyoteTime -= Time.deltaTime;
        }

        // Check if the player can jump
        if (jumpPressed && (IsGrounded() || coyoteTime > 0f) && !isJumping)
        {
            currentVelocity.y = jumpVelocity;

            isJumping = true;

            // Disable Unity gravity
            playerRB.gravityScale = 0f;

            // Reset coyote time
            coyoteTime = 0f;
        }

        jumpPressed = false;

        // Apply our own gravity
        if (isJumping)
        {
            currentVelocity.y += jumpGravity * Time.deltaTime;
        }

        // Task 2 - Terminal Velocity
        if (currentVelocity.y < -terminalSpeed)
        {
            currentVelocity.y = -terminalSpeed;
        }
        // Check if the player has landed
        if (isJumping && IsGrounded() && currentVelocity.y <= 0f)
        {
            currentVelocity.y = 0f;

            isJumping = false;

            // Restore original gravity
            playerRB.gravityScale = normalGravity;
        }


        //If we are not dashing, then apply input related stuff as normal (for horizontal motion)
        if (!isDashing)
        {
            currentVelocity = WalkUpdate(playerInput, currentVelocity);
        }
        else
        {
            if (dashTriggered)
            {
                if (lastFacingDirection == FacingDirection.left)
                {
                    currentVelocity.x = -dashSpeed;
                }
                else
                {
                    currentVelocity.x = dashSpeed;
                }

                dashTriggered = false;
            }

            timeDashing += Time.deltaTime;
            if (timeDashing > dashDuration)
            {
                isDashing = false;
                timeDashing = 0f;
            }
        }
        //Run the dash logic for this otherwise

        playerRB.linearVelocity = currentVelocity;
    }


    private Vector2 WalkUpdate(Vector2 playerInput, Vector2 currentVelocity)
    {
        if (playerInput.x != 0)
        {
            currentVelocity.x += playerInput.x * acceleration * Time.deltaTime;
        }
        else
        {
            //Player is not pressing keys, so we are decelerating
            float changeInXVelocity = Mathf.Sign(currentVelocity.x) * deceleration * Time.deltaTime;

            //If the change would make the velocity switch directions, then stop
            if (Mathf.Abs(changeInXVelocity) > Mathf.Abs(currentVelocity.x))
            {
                currentVelocity.x = 0f;
            }
            //Else, decelerate as normal
            else
            {
                currentVelocity.x -= changeInXVelocity;
            }
        }

        if (Mathf.Abs(currentVelocity.x) > maxSpeed)
        {
            currentVelocity.x = maxSpeed * Mathf.Sign(currentVelocity.x);

            //Mathf.Clamp(-maxSpeed, maxSpeed, );
        }

        return currentVelocity;
    }

    public bool IsWalking()
    {
        return playerRB.linearVelocity.x != 0;
    }
    public bool IsGrounded()
    {
        //THE ORDER OF THE PARAMETERS MATTERS!!!
        bool isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundMask);
        //Debug.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance, Color.red);
        return isGrounded;
    }

    public bool IsDashing()
    {
        bool isDashing = playerInput.x != 0 && Keyboard.current.shiftKey.isPressed;

        return isDashing;
    }

    public FacingDirection GetFacingDirection()
    {
        if (playerRB.linearVelocityX > 0)
        {
            lastFacingDirection = FacingDirection.right;
        }
        else if (playerRB.linearVelocityX < 0)
        {
            lastFacingDirection = FacingDirection.left;
        }

        return lastFacingDirection;
    }
}



