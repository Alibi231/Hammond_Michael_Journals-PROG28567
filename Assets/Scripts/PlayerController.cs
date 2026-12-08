using Unity.VisualScripting;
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
    public float gravity;
    public float apexHeight;
    public float apexTime;
    public float velocity;
    private float jumpVelocity;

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
        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        jumpVelocity = 2 * apexHeight / apexTime;
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        djGravity = -2 * djApexHeight / Mathf.Pow(djApexTime, 2);
        djJumpVelocity = 2 * djApexHeight / djApexTime;
    }

    void Update()
    {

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

        if (Keyboard.current.qKey.isPressed)
        {
            Dash();
        }
        // The input from the player needs to be determined and
        // then passed in the to the MovementUpdate which should
        // manage the actual movement of the character.

        MovementUpdate(playerInput);
    }

    private void Dash()
    {
        if (!canDash || IsGrounded())
        {
            return;
        }
        canDash = false;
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
        
        if (col.IsTouchingLayers(LayerMask.GetMask("Spring")))
        {
            velocity = 20;
        }


        if (canDash)
        {
            rb.linearVelocity = new Vector2(playerInput.x * speed, velocity);
            
        } else
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, velocity);
        }

        if (IsGrounded())
        {
            canDash = true;
            hasDoubleJump = true;
        }

        IsWalking();
        facing = GetFacingDirection();
        if (Keyboard.current.wKey.isPressed && currentCoyoteTime > 0)
        {
            velocity = jumpVelocity;
            playerInput.y = 0f;
            currentCoyoteTime = 0;
        } else if (IsGrounded())
        {
            currentCoyoteTime = coyoteTime;
            velocity = 0f;
        } else
        {
            currentCoyoteTime -= Time.deltaTime;
            if (currentCoyoteTime <= 0)
            {
                if (Keyboard.current.wKey.wasPressedThisFrame && hasDoubleJump)
                {
                    velocity = djJumpVelocity;
                    hasDoubleJump = false;
                }

                if (hasDoubleJump)
                {
                    velocity += gravity * Time.deltaTime;
                }
                else
                {
                    velocity += djGravity * Time.deltaTime;
                }

                if (velocity < terminalSpeed)
                {
                    velocity = terminalSpeed;
                }
            }
            
        }

    }

    public bool IsWalking()
    {
        if (playerInput.x != 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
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
