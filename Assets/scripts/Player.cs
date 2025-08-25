using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }
    void Start()
    {

    }

    
    void Update()
    {
        MovePlayer();
    }
    void MovePlayer()
    {
        Vector2 playerIput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        rb.linearVelocity= playerIput.normalized*moveSpeed;
        if (playerIput.x < 0)
        {
            spriteRenderer.flipX = true;
        }else if (playerIput.x > 0)
        {
            spriteRenderer.flipX= false;
        }
        if (playerIput != Vector2.zero)
        {
            animator.SetBool("IsRun", true);
        }
        else
        {
            animator.SetBool("IsRun",false);
        }
    }
}
