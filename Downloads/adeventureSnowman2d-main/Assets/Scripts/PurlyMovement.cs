
// // // using UnityEngine;
// // // using UnityEngine.SceneManagement;

// // // public class PurlyMovement : MonoBehaviour
// // // {
// // //     [SerializeField] private float moveSpeed = 5f;
// // //     [SerializeField] private float jumpForce = 8f;

// // //     private Rigidbody2D rb;
// // //     private Animator animator;
// // //     private bool isGrounded;
// // //     private Vector3 originalScale;

// // //     void Start()
// // //     {
// // //         rb = GetComponent<Rigidbody2D>();
// // //         animator = GetComponent<Animator>();
// // //         originalScale = transform.localScale;
// // //     }

// // //     void Update()
// // //     {
        
// // //         float moveInput = Input.GetAxisRaw("Horizontal");

// // //         // Move left and right
// // //         rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

// // //         // Flip Purly
// // //         if (moveInput > 0)
// // //         {
// // //             transform.localScale = originalScale;
// // //             animator.SetBool("isRight", true);
// // //         }
// // //         else if (moveInput < 0)
// // //         {
// // //             transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
// // //             animator.SetBool("isRight", false);
// // //         }

// // //         // Walking animation
// // //         animator.SetBool("isWalking", moveInput != 0);

// // //         // Jump
// // //         if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
// // //         {
// // //             rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
// // //             isGrounded = false;
// // //             animator.SetTrigger("Jump");
// // //         }
// // //     }

// // //     private void OnCollisionEnter2D(Collision2D collision)
// // //     {
// // //         if (collision.gameObject.CompareTag("Ground"))
// // //         {
// // //             isGrounded = true;
// // //         }

// // //         if (collision.gameObject.CompareTag("Snowball"))
// // //         {
// // //             Die();
// // //         }
// // //     }

// // //     private void OnCollisionExit2D(Collision2D collision)
// // //     {
// // //         if (collision.gameObject.CompareTag("Ground"))
// // //         {
// // //             isGrounded = false;
// // //         }
// // //     }

// // //     private void OnTriggerEnter2D(Collider2D collision)
// // //     {
// // //         if (collision.CompareTag("Waterfall"))
// // //         {
// // //             Die();
// // //         }

// // //         if (collision.CompareTag("Balloon"))
// // //         {
// // //             Destroy(collision.gameObject);
// // //         }
// // //     }

// // //     private void Die()
// // //     {
// // //         SceneManager.LoadScene(SceneManager.GetActiveScene().name);
// // //     }
// // // }



// // using UnityEngine;
// // using UnityEngine.SceneManagement;

// // public class PurlyMovement : MonoBehaviour
// // {
// //     [SerializeField] private float speed = 5f;
// //     [SerializeField] private float jumpForce = 8f;
// //     [SerializeField] private Animator animator;

// //     private Rigidbody2D purly;
// //     private bool isGrounded;
// //     private Vector3 originalScale;

// //     void Awake()
// //     {
// //         purly = GetComponent<Rigidbody2D>();

// //         if (animator == null)
// //             animator = GetComponent<Animator>();

// //         originalScale = transform.localScale;
// //     }

// //     void Update()
// //     {
// //         HandleMovement();
// //         HandleJump();

// //         if (Input.GetKeyDown(KeyCode.Escape))
// //         {
// //             SceneManager.LoadScene("MenuScene");
// //         }
// //     }

// //     void FixedUpdate()
// //     {
// //         float moveX = 0f;

// //         if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
// //             moveX = -1f;

// //         if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
// //             moveX = 1f;

// //         purly.linearVelocity = new Vector2(moveX * speed, purly.linearVelocity.y);
// //     }

// //     private void HandleMovement()
// //     {
// //         bool left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
// //         bool right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);

// //         if (right)
// //         {
// //             transform.localScale = originalScale;
// //         }
// //         else if (left)
// //         {
// //             transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
// //         }

// //         animator.SetBool("isWalkingLeft", left);
// //         animator.SetBool("isWalkingRight", right);
// //     }

// //     private void HandleJump()
// //     {
// //         if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
// //         {
// //             purly.linearVelocity = new Vector2(purly.linearVelocity.x, jumpForce);
// //             isGrounded = false;
// //             animator.SetBool("isJumping", true);
// //         }
// //     }

// //     private void OnCollisionEnter2D(Collision2D collision)
// //     {
// //         if (collision.gameObject.CompareTag("Ground"))
// //         {
// //             isGrounded = true;
// //             animator.SetBool("isJumping", false);
// //         }

// //         if (collision.gameObject.CompareTag("Snowball"))
// //         {
// //             Die();
// //         }
// //     }

// //     private void OnCollisionExit2D(Collision2D collision)
// //     {
// //         if (collision.gameObject.CompareTag("Ground"))
// //         {
// //             isGrounded = false;
// //             animator.SetBool("isJumping", true);
// //         }
// //     }

// //     private void OnTriggerEnter2D(Collider2D collision)
// //     {
// //         if (collision.CompareTag("Waterfall"))
// //         {
// //             Die();
// //         }

// //         if (collision.CompareTag("Balloon"))
// //         {
// //             Destroy(collision.gameObject);
// //         }
// //     }

// //     private void Die()
// //     {
// //         SceneManager.LoadScene(SceneManager.GetActiveScene().name);
// //     }
// // }



// using UnityEngine;
// using UnityEngine.SceneManagement;
// using UnityEngine.InputSystem;

// public class PurlyMovement : MonoBehaviour
// {
//     [SerializeField] private float speed = 5f;
//     [SerializeField] private Animator animator;

//     public InputActionAsset inputActions;

//     private Rigidbody2D purly;

//     void Awake()
//     {
//         purly = GetComponent<Rigidbody2D>();

//         if (animator == null)
//         {
//             animator = GetComponent<Animator>();
//         }
//     }

//     void FixedUpdate()
//     {
//         float moveX = 0f;
//         float moveY = 0f;

//         if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
//             moveY = 1f;

//         if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
//             moveY = -1f;

//         if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
//             moveX = -1f;

//         if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
//             moveX = 1f;

//         Vector2 movement = new Vector2(moveX, moveY).normalized;
//         purly.linearVelocity = movement * speed;
//     }

//     void Update()
//     {
//         if (Keyboard.current.escapeKey.wasPressedThisFrame)
//         {
//             Time.timeScale = 1f;
//             SceneManager.LoadScene("MenuScene");
//         }

//         HandleMovement();
//     }

//     private void HandleMovement()
//     {
//         bool up = Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed;
//         bool left = Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed;
//         bool right = Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed;

//         animator.SetBool("isJumping", up);
//         animator.SetBool("isWalkingLeft", left);
//         animator.SetBool("isWalkingRight", right);
//     }
// }



using UnityEngine;
using UnityEngine.SceneManagement;

public class PurlyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private bool isGrounded;
    private Vector3 originalScale;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponent<Animator>();

        originalScale = transform.localScale;

        rb.freezeRotation = true;
    }

    void Update()
    {
        HandleJump();
        HandleAnimations();
    }

    void FixedUpdate()
    {
        float moveX = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            moveX = -1f;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            moveX = 1f;

        rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);

        if (moveX > 0)
            transform.localScale = originalScale;
        else if (moveX < 0)
            transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
    }

    private void HandleJump()
    {
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;

            if (animator != null)
                animator.SetBool("isJumping", true);
        }
    }

    private void HandleAnimations()
    {
        bool left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        bool right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);

        if (animator != null)
        {
            animator.SetBool("isWalkingLeft", left);
            animator.SetBool("isWalkingRight", right);
            animator.SetBool("isJumping", !isGrounded);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;

            if (animator != null)
                animator.SetBool("isJumping", false);
        }

        if (collision.gameObject.CompareTag("Snowball"))
        {
            Die();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Waterfall"))
        {
            Die();
        }

        if (collision.CompareTag("Balloon"))
        {
            Destroy(collision.gameObject);
        }
    }

    private void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}