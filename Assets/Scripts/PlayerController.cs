using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public Rigidbody2D rb;
    public Collider2D col;
    public Vector2 playerInput = new Vector2();
    public FacingDirection facing;

    public float dashStrength = 1f;
    public float velocity;
    public float gravity;
    public float apexHeight;
    public float apexTime;
    public float jumpVelocity;
    public float djGravity;
    public float djApexHeight;
    public float djApexTime;
    public float djJumpVelocity;

    public bool hasDoubleJump = true;


    public float coyoteTime;
    private float currentCoyoteTime;

    public bool canDash = true;
    public float terminalSpeed;
    public enum FacingDirection
    {
        left, right
    }

    void Start()
    {
        // Gets the Rigidbody and Collider of the player.
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        // Uses a series of physics formula's to get the gravity and jump velocity variables to give you the 
        // jump height and apex time you wanted.
        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        jumpVelocity = 2 * apexHeight / apexTime;

        // The same formula's as the above for the players double jump.
        djGravity = -2 * djApexHeight / Mathf.Pow(djApexTime, 2);
        djJumpVelocity = 2 * djApexHeight / djApexTime;
    }

    void Update()
    {
        // Changes the playerInput vector based on the keys pressed.
        if (Keyboard.current.aKey.isPressed)
        {
            playerInput.x = -1f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            playerInput.x = 1f;
        } else
        {
            playerInput.x = 0f;
        }

        if (Keyboard.current.wKey.isPressed)
        {
            playerInput.y = 1f;
        }

        // Calls the Dash function if the player presses the Q key.
        if (Keyboard.current.qKey.isPressed)
        {
            Dash();
        }

        //Updates player movement using the playerInput vector.
        MovementUpdate(playerInput);
    }

    private void Dash()
    {
        // Return without completing the function if the player is on the ground, or has already dashed. 
        if (!canDash || IsGrounded())
        {
            return;
        }
        // Prevent multiple dashes in one jump
        canDash = false;

        // Change the direction of the velocity based on the direction of the player.
        if (facing == FacingDirection.right)
        {
            rb.linearVelocity = new Vector2(Vector2.right.x * dashStrength, velocity);
        }
        else if (facing == FacingDirection.left)
        {
            rb.linearVelocity = new Vector2(Vector2.left.x * dashStrength, velocity);
        }
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        // Checks if the player is touching a spring.
        if (col.IsTouchingLayers(LayerMask.GetMask("Spring")))
        {
            // Sets the players velocity to 20 if they do.
            velocity = 20;
        }


        // If the player can dash, that means they haven't yet, which means they can move normally.
        if (canDash)
        {
            rb.linearVelocity = new Vector2(playerInput.x * speed, velocity);
            
        } else
        {
            // If not, the player is unable to change the velocity if its higher than their typical speed
            // This is to prevent the player from cancelling out the dash.
            if(rb.linearVelocityX > speed * 1.5 || rb.linearVelocityX < -speed * 1.5)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, velocity);
            } else
            {
                // Once the dash has slowed down to the players normal speed, they regain control again.
                rb.linearVelocity = new Vector2(playerInput.x * speed, velocity);
            }
            
        }

        if (IsGrounded())
        {
            // Give the player back their dash and double jump when they hit the ground.
            canDash = true;
            hasDoubleJump = true;
        }

        IsWalking();
        facing = GetFacingDirection();

        // Checks if the player is pressing jump, and is within the coyote time window.
        if (Keyboard.current.wKey.isPressed && currentCoyoteTime > 0)
        {
            velocity = jumpVelocity;
            playerInput.y = 0f;
            currentCoyoteTime = 0;
        } else if (IsGrounded())
        {
            // If they aren't pressing jump and are grounded, reset coyote time and velocity. 
            currentCoyoteTime = coyoteTime;
            velocity = 0f;
        } else
        {
            // This code runs if the player is in the air.
            currentCoyoteTime -= Time.deltaTime;

            // If coyote time has run out, the player starts falling and gains access to double jump.
            if (currentCoyoteTime <= 0)
            {
                // If the player presses jump and has double jump in the air
                if (Keyboard.current.wKey.wasPressedThisFrame && hasDoubleJump)
                {
                    //  Set velocity to djVelocity, jump, and reset horizontal velocity.
                    velocity = djJumpVelocity;
                    hasDoubleJump = false;
                    rb.linearVelocity = new Vector2(0, velocity);
                }

                // If the player has their double jump, they fall normally, otherwise they fall faster
                if (hasDoubleJump)
                {
                    velocity += gravity * Time.deltaTime;
                }
                else
                {
                    velocity += djGravity * Time.deltaTime;
                }

                // Set players velocity to terminal if it's lower so they don't fall too fast. 
                if (velocity < terminalSpeed)
                {
                    velocity = terminalSpeed;
                }
            }
            
        }

    }

    public bool IsWalking()
    {
        // Checks if the player is moving left or right.
        if (playerInput.x != 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // Checks if the player is grounded by seeing if they are touching the ground layer.
    public bool IsGrounded()
    {
        return col.IsTouchingLayers(LayerMask.GetMask("Ground"));
    }

    public FacingDirection GetFacingDirection()
    {
        if (playerInput.x > 0)
        {
            return FacingDirection.right;
        }
        else if (playerInput.x < 0)
        {
            return FacingDirection.left;
        } else
        {
            return facing;
        }
    }
}
