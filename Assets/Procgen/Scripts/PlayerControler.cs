using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerControler : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private bool isDead=false;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private PlayerInput playerInput;
    //输入变量
    private Vector2 moveInput;
    private InputAction moveAction;
    private Animator anim;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["Move"];
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        anim=GetComponent<Animator>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        setAnim(); 
    }
    void FixedUpdate()
    {
        Move();
    }
    void Move()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        Vector2 velocity = moveInput * speed;
        rb.linearVelocity = velocity;
    }
    void setAnim(){
        if(rb.linearVelocity!=Vector2.zero){
            anim.SetBool("isMoving",true);
        }
        if(rb.linearVelocity==Vector2.zero){
            anim.SetBool("isMoving",false);
        }
    }
}
