using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Animator anim;

    PlayerControls controls;
    private float direction = 0f;
    public float speed;
    public float jumpSpeed;

    private bool isGrounded = false;
    private bool isFacingRight = true;

    public Rigidbody2D rB;

    private ContactFilter2D groundContactFilter;

    private void Awake()
    {
        controls = new PlayerControls();
        controls.Enable();

        controls.Move.Move.performed += ctx =>
        {
            direction = ctx.ReadValue<float>();
        };

        controls.Move.Jump.performed += ctx => Jump();

        groundContactFilter.SetLayerMask(groundLayer);
        groundContactFilter.SetNormalAngle(45f, 135f);
    }

    private void FixedUpdate()
    {
        isGrounded = rB.IsTouching(groundContactFilter);
        rB.linearVelocity = new Vector2(direction * speed, rB.linearVelocity.y);

        if (isFacingRight && direction < 0 || !isFacingRight && direction > 0)
        {
            Flip();
        }

        AnimParams();
    }

    private void AnimParams()
    {
        anim.SetFloat("Speed", Mathf.Abs(direction));
        anim.SetBool("Grounded", isGrounded);
    }

    public void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.localScale = new Vector2(transform.localScale.x * -1, transform.localScale.y);
    }

    public void Jump()
    {
        if (!isGrounded) return;
        rB.linearVelocity = new Vector2(rB.linearVelocity.x, jumpSpeed);
        isGrounded = false;
        anim.SetTrigger("Jump");
    }
}
