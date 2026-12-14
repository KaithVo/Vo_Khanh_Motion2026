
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


    private float jumpVelocity;
    private float jumpGravity;
    private float normalGravity;

    // Task 2 - Terminal Velocity
    public float terminalSpeed;

    // Task 3 - Coyote Time
    public float coyoteTime;

    //This is storing the last direction that the character has been facing
    private FacingDirection lastFacingDirection = FacingDirection.right;
    private Vector2 playerInput;


    //Charging Mechanic
    [Header("Charge Setting")]
    public SpriteRenderer playerSprite;

    public Color chargingColor = Color.red;
    private Color normalColor;

    private bool isCharging = false;
    private float chargeTimer = 0f;
    public float maxChargeTime = 3f;


    //Double Jump

    [Header("Double jump Setting")]

    public int maxJumpCount = 2; // single + double jump

    private int jumpCount = 0; // how many jumps done currently
    private bool isJumping = false;

    public float apexHeightFirstJump;
    public float apexTimeFirstJump;

    public float apexHeightSecondJump;
    public float apexTimeSecondJump;

    private float jumpVelocityFirstJump;
    private float jumpGravityFirstJump;

    private float jumpVelocitySecondJump;
    private float jumpGravitySecondJump;

    private bool jumpPressed = false;



    [Header("Bouncy Wall")]
    public float wallBounceSpeed = 5f;

    private bool isWallBouncing;


    // Start is called before the first frame update
    void Start()
    {
        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;

        normalGravity = playerRB.gravityScale;

        jumpVelocityFirstJump = (2f * apexHeightFirstJump) / apexTimeFirstJump;
        jumpGravityFirstJump = (-2f * apexHeightFirstJump) / ( apexTimeFirstJump * apexTimeFirstJump);

        jumpVelocitySecondJump = (3f * apexHeightSecondJump) / apexTimeSecondJump;
        jumpGravitySecondJump = (-3f * apexHeightSecondJump) / (apexTimeSecondJump * apexTimeSecondJump);


        //Normal sprite color at the start
        normalColor = playerSprite.color;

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
        //if hold shift and not dashing, means its charging, starts timing, nd change color
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && !isDashing)
        {

            isCharging = true;
            chargeTimer = 0f;
            playerSprite.color = chargingColor;
        }

        if (isCharging)
        {
            chargeTimer += Time.deltaTime;
            chargeTimer = Mathf.Clamp(chargeTimer, 0f, maxChargeTime);

            if (Keyboard.current.leftShiftKey.wasReleasedThisFrame)
            {
                isCharging = false;
                isDashing = true;
                dashTriggered = true;
                timeDashing = 0f;

                // Return to the normal sprite colour
                playerSprite.color = normalColor;
            }
        }



        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpPressed = true;
        }

    }

    private void MovementUpdate(Vector2 playerInput)
    {

        Vector2 currentVelocity = playerRB.linearVelocity;

        if (IsGrounded())
        {
            jumpCount = 0;
            isJumping = false;
            playerRB.gravityScale = normalGravity; // Ensure gravity reset on ground
        }

        // Handle jump press to allow single or double jump:
        if (jumpPressed)
        {
            if (jumpCount < maxJumpCount)
            {
                jumpCount++;
                isJumping = true;

                if (jumpCount == 1)
                {
                    currentVelocity.y = jumpVelocityFirstJump;
                    playerRB.gravityScale = 0f; // Disable default gravity to use custom
                }
                else if (jumpCount == 2)
                {
                    currentVelocity.y = jumpVelocitySecondJump;
                    playerRB.gravityScale = 0f; // Disable default gravity to use custom
                }
            }
            jumpPressed = false;
        }

        // Apply custom gravity according to jump count while jumping:
        if (isJumping)
        {
            if (jumpCount == 1)
            {
                currentVelocity.y += jumpGravityFirstJump * Time.deltaTime;
            }
            else if (jumpCount == 2)
            {
                currentVelocity.y += jumpGravitySecondJump * Time.deltaTime;
            }
        }

        // Terminal velocity clamp:
        if (currentVelocity.y < -terminalSpeed)
        {
            currentVelocity.y = -terminalSpeed;
        }

        // When player lands:
        if (IsGrounded() && currentVelocity.y <= 0f)
        {
            jumpCount = 0;
            isJumping = false;
            currentVelocity.y = 0f;
            playerRB.gravityScale = normalGravity; // Restore default gravity
        }



        //If we are not dashing, then apply input related stuff as normal (for horizontal motion)
        if (isCharging)
        {
            currentVelocity.x = 0f;
        }
        else if (!isDashing)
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
        //bool isDashing = playerInput.x != 0 && Keyboard.current.leftshiftKey.wasPressed;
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Something hit the Bouncy Wall!");

        PlayerController player =
            collision.collider.GetComponentInParent<PlayerController>();

        if (player == null)
        {
            Debug.Log("PlayerController was not found!");
            return;
        }

        Debug.Log("Player detected!");
    }


}



