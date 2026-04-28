using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    private float moveX;
    private Vector2 movement;

    public float MoveSpeed = 5f;
    public float JumpForce = 10f;

    public LayerMask GroundLayer;
    public bool OnGround;

    void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        OnGround = true;
    }

    void Update()
    {
        moveX = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && OnGround)
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, JumpForce);
            OnGround = false;
        }
    }

    void FixedUpdate()
    {
        movement = new Vector2(moveX * MoveSpeed, _rigidbody.linearVelocity.y);
        _rigidbody.linearVelocity = movement;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & GroundLayer) != 0)
        {
            OnGround = true;
        }
    }
}