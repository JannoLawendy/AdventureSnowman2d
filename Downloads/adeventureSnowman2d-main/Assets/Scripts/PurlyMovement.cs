using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PurlyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private Animator animator;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip splashClip;
    [SerializeField] private AudioClip gameOverClip;

    [Header("Particles")]
    [SerializeField] private ParticleSystem waterSplashParticle;

    private Rigidbody2D rb;
    private AudioSource audioSource;
    private bool isGrounded;
    private bool isDead;
    private Vector3 originalScale;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (animator == null)
            animator = GetComponent<Animator>();

        originalScale = transform.localScale;
        rb.freezeRotation = true;
    }

    void Update()
    {
        if (isDead) return;
        HandleJump();
        HandleAnimations();
    }

    void FixedUpdate()
    {
        if (isDead) return;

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

            PlaySound(jumpClip);

            if (animator != null)
                animator.SetBool("isJumping", true);
        }
    }

    private void HandleAnimations()
    {
        if (animator == null) return;

        bool left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        bool right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);

        animator.SetBool("isWalkingLeft", left);
        animator.SetBool("isWalkingRight", right);
        animator.SetBool("isJumping", !isGrounded);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            if (!isGrounded)
            {
                PlaySound(splashClip);

                if (waterSplashParticle != null)
                {
                    waterSplashParticle.transform.position = transform.position + Vector3.down * 0.5f;
                    waterSplashParticle.Play();
                }
            }

            isGrounded = true;

            if (animator != null)
                animator.SetBool("isJumping", false);
        }

        if (collision.gameObject.CompareTag("Snowball"))
            Die();
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Waterfall"))
            Die();

        if (collision.CompareTag("Balloon"))
            Destroy(collision.gameObject);
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        rb.linearVelocity = Vector2.zero;

        if (animator != null)
            animator.SetBool("isJumping", false);

        StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        string playerName = PlayerPrefs.GetString("PlayerName", "Unknown");
        int finalScore = ScoreManager.Instance != null ? ScoreManager.Instance.GetScore() : 0;
        GameData.SaveScore(playerName, finalScore);

        if (gameOverClip != null)
        {
            audioSource.PlayOneShot(gameOverClip);
            yield return new WaitForSeconds(gameOverClip.length);
        }
        else
        {
            yield return new WaitForSeconds(1f);
        }

        SceneManager.LoadScene("HighScoreScene");
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }
}
