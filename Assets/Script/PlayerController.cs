using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float maxSpeed = 2.5f; //ความเร็วสูงสุด
    [SerializeField] private float acceleration = 4.5f; //ความเร่ง
    [SerializeField] private float deceleration = 8f; //ความหน่วง

    [Header("Optional: Inertia")]
    [SerializeField] private float drag = 3f; //ความเฉื่อย

    private Rigidbody2D rb;
    private float inputX;
    private bool facingRight = true;

    public bool canMove = true;
    public bool isInverted = false;

    private float inverseMultiplier = 1f;

    private void OnEnable()
    {
        // สั่งให้ระบบคอยจับตาดูว่ามีการโหลด Scene ใหม่หรือไม่
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // ยกเลิกการจับตาดูเมื่อตัวละครถูกลบ (ป้องกัน Error)
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // ฟังก์ชันนี้จะทำงานแบบอัตโนมัติ "ทุกครั้งที่โหลดด่านใหม่เสร็จ"
        if (scene.name == "Level2-2")
        {
            isInverted = true;
            Debug.Log("เข้า Level2-2: เปิดโหมดเดินกลับด้าน (isInverted = true)");
        }
        else
        {
            isInverted = false;
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.drag = drag;
    }

    void Update()
    {
        if (!canMove)
        {
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            return;
        }

        inputX = Input.GetAxisRaw("Horizontal");

        if (inputX == 0)
        {
            inputX = MobileMoveZone.currentMoveInput;
        }

        if (isInverted)
        {
            inputX = -inputX;
        }

        HandleFlip();
        /*Debug.Log(
            $"InputX: {inputX} | " +
            $"VelocityX: {rb.velocity.x:F2} | " +
            $"FacingRight: {facingRight}"
        );*/
    }

    void FixedUpdate() //สำหรับฟิสิกส์
    {
        float targetSpeed = inputX * maxSpeed;
        float speedDiff = targetSpeed - rb.velocity.x; 

        float accelRate = Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration;

        float movement = speedDiff * accelRate;

        rb.AddForce(Vector2.right * movement);

        
    }

    void HandleFlip()
    {
        if (inputX > 0 && !facingRight)
        {
            Flip();
        }
        else if (inputX < 0 && facingRight)
        {
            Flip();
        }
    }

    void Flip()
    {
        facingRight = !facingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
