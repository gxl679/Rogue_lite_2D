using UnityEngine;
using UnityEngine.InputSystem;

public class FlipController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D entity;
    [Header("Flip Renferences")]
    [SerializeField]private bool useMouseForFliping=false;
    [SerializeField]private bool flipX=true;
    private bool isFacingRight=true;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(useMouseForFliping)
        {
            FlipBaseOnMouse();
        }
        else
        {
            FlipBaseOnInput();
        }
        
    }
    private void FlipBaseOnInput()
    {
        //检查是否有标志性水平输入
        if (Mathf.Abs(entity.linearVelocityX) > 0.1f)
        {
            bool shouldFaceRight = entity.linearVelocityX > 0f;
            if (shouldFaceRight != isFacingRight)
            {
                FlipSprite(shouldFaceRight);
            }
        }
    }
    private void FlipBaseOnMouse()
    {
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        bool shouldFaceRight = mouseWorldPosition.x > transform.position.x;
        if (shouldFaceRight != isFacingRight)
        {
            FlipSprite(shouldFaceRight);
        }
    }

    private void FlipSprite(bool faceRight)
    {
        isFacingRight = faceRight;
        if (flipX)
        {
            spriteRenderer.flipX = !isFacingRight;//通过缩放来翻转角色
        }
        else
        {
            transform.rotation = Quaternion.Euler(0f, faceRight ? 0f : 180f, 0f);//通过旋转来翻转角色
        }
    }
    public void SetFlipingMode(bool useMouse)
    {
        useMouseForFliping = useMouse;
    }
}
