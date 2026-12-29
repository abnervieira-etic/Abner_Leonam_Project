using System.Collections;
using UnityEngine;

public class Player1 : MonoBehaviour
{
    [SerializeField] float speed = 2f;
    Rigidbody2D rb; 
    [SerializeField] float maxJumpForce = 5f;
    public float MaxJumpForce { get => maxJumpForce; set => maxJumpForce = value; }
    [SerializeField] float minJumpForce = 1.5f;
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private float distance = 1f;
    private bool isGrounded;
    public bool Grounded { get => isGrounded; set => isGrounded = value; }
    private float jumpChargeRate = 10f;
    float moveX;
    float currentJumpForce;
    bool isJumping;
    public bool Flying { get => isJumping; set => isJumping = value; }
    private Vector3 pPos;
    public static Player1 P1instance;
    public static Player1 P2instance;
    public int player;
    public SpriteRenderer leg;
    public Vector3 spawnPos;

    public KeyCode jumpKey = KeyCode.H;
    public bool canMove;
    public float Speed { get => speed; set => speed = value; }
    public bool CanFly { get; set; }

    void Awake()
    {
        pPos = spawnPos;
        
        if (player == 1) P1instance = this;
        else if (player == 2) P2instance = this;
    }
    void Start()
    {   
        canMove = true;
        rb = GetComponent<Rigidbody2D>();       
        transform.position = pPos;
    }

    public void ResetPos()
    {
        StartCoroutine(BlockMove());
        rb.linearVelocity = Vector2.zero;
        transform.position = pPos;
    }

    IEnumerator BlockMove()
    {
        canMove = false;
        yield return new WaitForSeconds(2f);
        canMove = true;
    }
    void Update()
    {
        IsGrounded();
        ChargeJump();
    }

    void IsGrounded()
    {                   
       isGrounded = Physics2D.Raycast(transform.position,Vector2.down,distance, whatIsGround);

       if (isGrounded)
       {
           currentJumpForce = minJumpForce; 
       }
    }
    void OnDrawGizmos()
    {
        
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down*distance);

    }


    void ChargeJump()
    {

        if (Input.GetKeyDown(jumpKey) && (isGrounded || CanFly))
        {
            isJumping = true;
            currentJumpForce = minJumpForce;
        }

        if (Input.GetKey(jumpKey) && isJumping)
        {
            currentJumpForce += jumpChargeRate * Time.deltaTime;
            currentJumpForce = Mathf.Clamp(currentJumpForce, minJumpForce, maxJumpForce);
            rb.linearVelocityY = currentJumpForce;

        if (currentJumpForce >= maxJumpForce)
            isJumping = false;
        }

        if (Input.GetKeyUp(jumpKey))
        {
            isJumping = false;
            currentJumpForce = minJumpForce;
        }
    }


    void FixedUpdate()
    {
        Movement();
    }

    void Movement()
    {
        if (!canMove) return;
        rb.linearVelocityX = Input.GetAxis("Horizontal"+ player) * speed; 
    }
}