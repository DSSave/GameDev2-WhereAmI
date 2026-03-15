using UnityEngine;
using TMPro;
using Unity.Cinemachine;
using System.Collections;

public class InteractionSystem : MonoBehaviour
{
    [Header("UI References")]
    public GameObject hintPanel;
    //public TextMeshProUGUI hintText;

    [Space(10)]
    public GameObject passwordPanel;
    public TMP_InputField passwordInput;
    public TextMeshProUGUI questionText;

    [Header("Cameras Shake")]
    public CinemachineCamera mainCamera;
    public float shakeDuration = 0.5f; //ระยะเวลาสั่น
    public float shakeIntensity = 2.0f; //ความแรงการสั่น

    [Space(10)]
    public float uiShakeIntensity = 10.0f; //ความแรงการสั่น UI
    public float uiShakeDuration = 0.5f; //ระยะเวลาสั่น UI

    // ตัวแปรเช็คสถานะ
    private bool isPlayerNearbyHint = false;
    private bool isPlayerNearbyDoor = false;
    private bool hasSeenHint = false; // เช็คว่าชนครั้งแรกไหม
    private bool hasSeenDoor = false; // เช็คว่าชนประตูครั้งแรกไหม

    // ข้อมูลของป้าย/ประตู ที่ผู้เล่นกำลังยืนอยู่
    private string currentHintText;
    private string currentCorrectPassword;
    private int nextLevelIndex;

    private CinemachineBasicMultiChannelPerlin noiseComponent;
    private float uiCooldown = 0f; // ป้องกันการเผลอกดปุ่มเปิด/ปิดรัวๆ
    private PlayerController player;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();
        CloseUI();

        if (mainCamera != null)
        {
            noiseComponent = mainCamera.GetComponent<CinemachineBasicMultiChannelPerlin>();
        }
    }

    void Update()
    {
        // อัปเดตคูลดาวน์ของ UI
        if (uiCooldown > 0) uiCooldown -= Time.deltaTime;

        // ----------------------------------------------------
        // กรณีที่ 1: ถ้าหน้าต่าง Password เปิดอยู่ (รอผู้เล่นพิมพ์)
        // ----------------------------------------------------
        if (passwordPanel.activeSelf)
        {
            // ถ้ากด Enter ให้เช็ครหัสผ่าน
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                CheckPassword();
            }
            return; // หยุดการทำงานส่วนอื่นใน Update ชั่วคราวเพื่อให้พิมพ์รหัสได้สบายๆ
        }

        // ----------------------------------------------------
        // กรณีที่ 2: ถ้าหน้าต่าง Hint (ป้าย) เปิดอยู่
        // ----------------------------------------------------
        if (hintPanel.activeSelf && uiCooldown <= 0)
        {
            // เช็คว่ามีการกดปุ่ม E หรือไม่
            bool pressInteract = Input.GetKeyDown(KeyCode.E);

            // เช็คว่ามีการขยับตัวหรือไม่ (ใช้ระบบ Input แกนเดิมของคุณ)
            bool isMoving = Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f ||
                            Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f ||
                            Mathf.Abs(MobileMoveZone.currentMoveInput) > 0;

            // ถ้ากด E หรือมีการเดิน ให้ปิดหน้า Hint ทันที
            if (pressInteract || isMoving)
            {
                CloseUI();
            }
            return;
        }

        // ----------------------------------------------------
        // กรณีที่ 3: ถ้าไม่มี UI อะไรเปิดอยู่เลย และผู้เล่นยืนอยู่ในระยะ
        // ----------------------------------------------------
        if (!hintPanel.activeSelf && !passwordPanel.activeSelf && uiCooldown <= 0)
        {
            // ถ้ากด E ให้เปิด UI ตามสิ่งที่ยืนอยู่ใกล้
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (isPlayerNearbyHint) OpenHint(currentHintText);
                else if (isPlayerNearbyDoor) OpenPasswordUI();
            }
        }
    }

    public void OnInteractTapped(string targetType)
    {
        if (hintPanel.activeSelf || passwordPanel.activeSelf || uiCooldown > 0) return;

        // ถ้าแตะป้าย และผู้เล่นยืนอยู่ในระยะ
        if (targetType == "Sign" && isPlayerNearbyHint)
        {
            OpenHint(currentHintText);
        }
        // ถ้าแตะประตู และผู้เล่นยืนอยู่ในระยะ
        else if (targetType == "Door" && isPlayerNearbyDoor)
        {
            OpenPasswordUI();
        }
    }

    // ==========================================
    // ระบบการเปิด / ปิด UI ทั่วไป
    // ==========================================

    // สั่งหยุด/เดิน Player
    void SetPlayerMovement(bool canMove)
    {
        if(player == null) player = FindObjectOfType<PlayerController>();
        if (player != null) player.canMove = canMove;
    }

    // ปิด UI ทั้งหมด
    public void CloseUI()
    {
        hintPanel.SetActive(false);
        passwordPanel.SetActive(false);

        uiCooldown = 0.3f; // หน่วงเวลาสั้นๆ หลังปิด
        SetPlayerMovement(true);
    }

    // ==========================================
    // ระบบ ป้าย (Hint)
    // ==========================================

    public void TriggerHintEnter(string text)
    {
        isPlayerNearbyHint = true;
        currentHintText = text;

        if (!hasSeenHint) //ชนครั้งแรกให้เด้งเปิดเอง
        {
            OpenHint(text);
            hasSeenHint = true;
        }
    }

    public void TriggerHintExit()
    {
        isPlayerNearbyHint = false;
        CloseUI(); // เดินออกให้ปิด
    }

    void OpenHint(string text)
    {
        hintPanel.SetActive(true);
        passwordPanel.SetActive(false);

        // ถ้าคุณเปิดใช้ hintText.text ก็ Uncomment บรรทัดล่างนี้ได้เลยครับ
        // if(hintText != null) hintText.text = text;

        uiCooldown = 0.3f; // หน่วงเวลาป้องกันการกดปิดทันที
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SetPlayerMovement(false);
    }

    // ==========================================
    // ระบบ ประตู (Password Door)
    // ==========================================

    public void TriggerDoorEnter(int levelToGo, string password, string question)
    {
        isPlayerNearbyDoor = true;
        nextLevelIndex = levelToGo;
        currentCorrectPassword = password;
        if (questionText) questionText.text = question;
    }

    public void TriggerDoorExit()
    {
        isPlayerNearbyDoor = false;
        CloseUI(); //เดินออกให้ปิด
    }

    void OpenPasswordUI()
    {
        passwordPanel.SetActive(true);
        hintPanel.SetActive(false);

        passwordInput.text = ""; //เคลียร์ช่องกรอก

        uiCooldown = 0.3f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SetPlayerMovement(false);
    }

    // Submit Password
    public void CheckPassword()
    {
        if (passwordInput.text.Trim().Equals(currentCorrectPassword, System.StringComparison.OrdinalIgnoreCase))
        {
            // ตอบถูก!
            Debug.Log("Password Correct! Moving to next random level...");
            CloseUI();

            Ending endingScript = FindObjectOfType<Ending>();

            if (endingScript != null)
            {
                // ถ้ามี (แปลว่านี่คือประตูด่าน 7) -> ให้โชว์ UI ฉากจบ 2 ทางเลือก
                Debug.Log("Triggering Ending Sequence!");
                endingScript.ShowEndingUI();
            }
            else
            {
                // ถ้าไม่มี (แปลว่านี่คือประตูด่าน 1-6 ปกติ) -> ให้สุ่มด่านต่อไปตามปกติ
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.LevelCleared();
                }
            }
            // ------------------------------------------
        }
        else
        {
            // ตอบผิด
            Debug.Log("Password Incorrect!");
            StartCoroutine(ShakeCamera());
            passwordInput.text = "";

            if (passwordPanel != null)
            {
                StartCoroutine(ShakeUI(passwordPanel.GetComponent<RectTransform>()));
            }

            passwordInput.ActivateInputField();
        }
    }

    // ==========================================
    // ระบบ Effect การสั่น
    // ==========================================

    IEnumerator ShakeUI(RectTransform targetUI)
    {
        if (targetUI == null) yield break;

        Vector3 originalPos = targetUI.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < uiShakeDuration)
        {
            float x = Random.Range(-1f, 1f) * uiShakeIntensity;
            float y = Random.Range(-1f, 1f) * uiShakeIntensity;

            targetUI.anchoredPosition = originalPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        targetUI.anchoredPosition = originalPos;
    }

    IEnumerator ShakeCamera()
    {
        if (noiseComponent != null)
        {
            noiseComponent.AmplitudeGain = shakeIntensity;
            yield return new WaitForSeconds(shakeDuration);
            noiseComponent.AmplitudeGain = 0f;
        }
    }
}