using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class PlayerControler : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private bool IsDead=false;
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
        if (PlayerHealth.Health <= 0)
        {
            IsDead = true;
        }
    }
    void FixedUpdate()
    {
        if (IsDead == false)
        {
            Move();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
        
    }
    void Move()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        Vector2 velocity = moveInput * speed;
        rb.linearVelocity = velocity;
    }
    void setAnim(){
        if (!IsDead)
        {
            if(rb.linearVelocity!=Vector2.zero)
            {
            anim.SetBool("isMoving",true);
            }
            if(rb.linearVelocity==Vector2.zero)
            {
            anim.SetBool("isMoving",false);
            }
            
        }
        if(IsDead)
        {
            anim.SetBool("isDead",true);
        }
    }
    private void ResetHealth()
    {
        PlayerHealth.Health=12;
        IsDead=false;
        ResetLevel();
    }
    private void ResetLevel()
    {
        //在这里实现重置关卡的逻辑，例如重新加载场景或重置玩家位置等
        //例如：
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
