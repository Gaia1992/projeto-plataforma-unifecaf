using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public float jump = 7f;

    private float move;
    private float vertical;
    private bool isOnFloor = true;
    private bool isMoving;

    private bool isOnLadder = false;
    private bool isClimbing = false;
    private float currentClimbSpeed = 4f;
    private float defaultGravity;

    public Rigidbody2D rb;
    public Animator anim;
    public SpriteRenderer sprite;

    private AudioSource jumpSound;

    void Start()
    {
        GameObject jumpObj = GameObject.Find("JumpSound");
        if (jumpObj != null)
        {
            jumpSound = jumpObj.GetComponent<AudioSource>();
        }

        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        if (sprite == null)
        {
            sprite = GetComponent<SpriteRenderer>();
        }

        if (anim == null)
        {
            anim = GetComponent<Animator>();
        }

        if (rb != null)
        {
            defaultGravity = rb.gravityScale;
        }
    }

    void Update()
    {
        move = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");

        if (!isOnLadder)
        {
            isClimbing = false;
        }
        else if (Mathf.Abs(vertical) > 0.01f)
        {
            isClimbing = true;
        }

        if (isClimbing)
        {
            if (rb != null)
            {
                rb.gravityScale = 0f;
                rb.linearVelocity = new Vector2(move * speed, vertical * currentClimbSpeed);
            }

            if (anim != null)
            {
                // Toca o loop apenas quando há movimento vertical na escada; pausa quando parado
                anim.speed = Mathf.Abs(vertical) > 0.01f ? 1f : 0f;
            }

            if (Input.GetButtonDown("Jump"))
            {
                isClimbing = false;
                if (anim != null)
                {
                    anim.speed = 1f;
                }
                if (rb != null)
                {
                    rb.gravityScale = defaultGravity;
                    rb.AddForce(new Vector2(rb.linearVelocity.x, jump), ForceMode2D.Impulse);
                }
                isOnFloor = false;
                if (jumpSound != null)
                {
                    jumpSound.Play();
                }
            }
        }
        else
        {
            if (anim != null)
            {
                anim.speed = 1f;
            }

            if (rb != null)
            {
                rb.gravityScale = defaultGravity;
                rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);
            }

            if (Input.GetButtonDown("Jump") && isOnFloor)
            {
                if (rb != null)
                {
                    rb.AddForce(new Vector2(rb.linearVelocity.x, jump), ForceMode2D.Impulse);
                }
                isOnFloor = false;
                if (jumpSound != null)
                {
                    jumpSound.Play();
                }
            }
        }

        if (move > 0)
        {
            isMoving = true;
            if (sprite != null) sprite.flipX = false;
        }
        else if (move < 0)
        {
            isMoving = true;
            if (sprite != null) sprite.flipX = true;
        }
        else
        {
            isMoving = false;
        }

        if (anim != null)
        {
            anim.SetBool("isMoving", isMoving);
            anim.SetBool("isOnFloor", isOnFloor);
            anim.SetBool("isClimbing", isClimbing);
        }
    }

    public void SetLadderState(bool onLadder, float climbSpeed)
    {
        isOnLadder = onLadder;
        currentClimbSpeed = climbSpeed;

        if (!onLadder)
        {
            isClimbing = false;
            if (anim != null)
            {
                anim.speed = 1f;
            }
            if (rb != null)
            {
                rb.gravityScale = defaultGravity;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Graund"))
        {
            isOnFloor = true;
        }
    }
}