using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Runtime.CompilerServices;


public class MovementController : MonoBehaviour
{
    public Rigidbody2D rb;
    float horizontal;
    [SerializeField] public float speed;
    public float jumpForce;

    [Header("Hold to jump setting")]
    public float maxJumpTime = 0.5f;
    public float holdForce;
    public bool isJumping;
    public float jumpTimeCounter;

    public float jumpDelay = 0.5f;
    public float jumpDelayTimer = 0f;
    public bool readyToJump;
    public float coyoteTime;
    public float coyoteTimer;


    public float jumpBufferTime = 0.1f;
    public float jumpBufferTimer;

    AudioManager audioManager;
    public Animator animator;
    public bool isGrounded;
    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    private void Update()
    {
        horizontal = Input.GetAxis("Horizontal");
        float targetSpeed = horizontal * speed;
        rb.linearVelocity = new Vector2(targetSpeed, rb.linearVelocity.y);

        DelayInput();

        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferTimer = jumpBufferTime;
        }
        else
        {
            jumpBufferTimer -= Time.deltaTime;
        }

        if (isGrounded)
        {
            rb.gravityScale = 3f;
            coyoteTimer = coyoteTime;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        if(jumpBufferTimer > 0 && coyoteTimer > 0 && readyToJump)
        {     
            jumpDelayTimer = jumpDelay;
            isJumping = true;
            jumpTimeCounter = maxJumpTime;
            audioManager.PlaySFX(audioManager.jump);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            animator.SetTrigger("stretch");
            jumpBufferTimer = 0;
        }

        if(Input.GetButton("Jump") && isJumping)
        {
            if(jumpTimeCounter > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, holdForce);
                jumpTimeCounter -= Time.deltaTime;
            }
        }
        else
        {
            isJumping = false;
        }

        if(Input.GetButtonUp("Jump") && rb.linearVelocity.y < 0)
        {
            rb.gravityScale = 4.5f;
            isJumping = false;
            coyoteTimer = 0;
        } 
            
    }

        private void DelayInput()
        {
            switch (jumpDelayTimer) 
            {
                case < 0:
                    readyToJump = true;
                    break;
                default:
                    readyToJump = false;
                    jumpDelayTimer -= Time.deltaTime;
                    break;
            }   
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Ground"))
            {
                animator.SetTrigger("squash");
                isGrounded = true;
            }
        }

        void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Ground"))
            {
                isGrounded = false;
            }
        }
}
