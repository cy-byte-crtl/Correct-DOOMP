using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class knight : MonoBehaviour
{
    public float moveSpeed = 5f;

    public float jumpForce = 10f;

    public float moveDir = 0;

    public float movefas = 0;
    private Rigidbody2D rb;

    private Animator animator;
    private bool isGrounded = false;

    public Transform groundCheck;

    public float groundCheckRadius = .2f;

    public LayerMask groundLayer;

    public Image[] lives;
    public int lifecount = 6;
    private SpriteRenderer sprite;

    private Vector3 spawnLocation;

    public GameObject sfxcoin;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
    }
        
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A)) moveDir = -1; //left
        if (Input.GetKey(KeyCode.D)) moveDir = 1; //rightif(
        if (
        (!Input.GetKey(KeyCode.A)) && !Input.GetKey(KeyCode.D) || //pressing none
        (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D)) //pressing both



        ) moveDir = 0;

        if (transform.position.y < -4)
        {
            transform.position = spawnLocation; 
        }
//hold 2 values 

        if (Input.GetKey(KeyCode.S)) movefas = -1; //down
        if (Input.GetKey(KeyCode.W)) movefas = 1; //up

        Vector2 movevec = new Vector2(moveDir, movefas);


        rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);

        if (rb.linearVelocity.x < 0) sprite.flipX = true;
        else if (rb.linearVelocity.x > 0) sprite.flipX = false;

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("IsJumping", !isGrounded);

        if (Input.GetKey(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        }
       

        if (Input.GetKey(KeyCode.LeftShift))
        {
            rb.linearVelocity = new Vector2(movevec.x * jumpForce, movevec.y * jumpForce);
        }

        movefas= 0;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.CompareTag("enemy"))
        {
            lifecount -= 1;
            if (lifecount <= 0)
            {
               lifecount = 0;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }


            lives[lifecount].enabled = false;
            
        }
        if (collision.gameObject.CompareTag("coin"))
        {
            GameObject temp = Instantiate(sfxcoin, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);
        }
    }



        private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }



    
}

     



