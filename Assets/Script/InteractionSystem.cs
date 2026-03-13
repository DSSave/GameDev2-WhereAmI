using UnityEngine;
using TMPro;
using Unity.Cinemachine;
using System.Collections;

public class InteractionSystem : MonoBehaviour
{
    [Header("UI References")]
    public GameObject hintPanel;
    //public TextMeshProUGUI hintText;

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

    private bool isPlayerNearbyHint = false;
    private bool isPlayerNearbyDoor = false;
    private bool hasSeenHint = false; //เช็คว่าชนครั้งแรกไหม

    private string currentCorrectPassword; // รหัสผ่านปัจจุบัน
    private int nextLevelIndex; //ด่านที่จะไป
    private CinemachineBasicMultiChannelPerlin noiseComponent;

    private float openTimeStamp = 0f;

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

    // Update is called once per frame
    void Update()
    {
        if (passwordPanel.activeSelf) //กด Enter
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                CheckPassword();
            }
            return;
        }
        if (hintPanel.activeSelf) //เดินออก
        {
            if (Time.time > openTimeStamp + 3f)
            {
                if (Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f ||
                    Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f)
                {
                    CloseUI();
                }
            }
        }
        if (Input.GetKeyDown(KeyCode.E)) //กด E
        {
            if (hintPanel.activeSelf || passwordPanel.activeSelf)
            {
                CloseUI();
                return;
            }

            //if (isPlayerNearbyHint) OpenHint(hintText.text);
            /*else*/ if (isPlayerNearbyDoor) OpenPasswordUI();
        }
    }

    // สั่งหยุด/เดิน Player
    void SetPlayerMovement(bool canMove)
    {
        if (player != null)
        {
            player.canMove = canMove;
        }
    }

    // ระบบ Hint
    public void TriggerHintEnter(string text)
    {
        isPlayerNearbyHint = true;
        //hintText.text = text;
        if (!hasSeenHint) //ชนครั้งแรกแล้วขึ้น
        {
            OpenHint(text);
            hasSeenHint = true;
        }
    }
    public void TriggerHintExit()
    {
        isPlayerNearbyHint = false;
        CloseUI(); //เดินออก
    }
    void OpenHint(string text)
    {
        hintPanel.SetActive(true);
        passwordPanel.SetActive(false);
        openTimeStamp = Time.time;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SetPlayerMovement(false);
    }

    // ระบบ Password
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
        CloseUI(); //เดินออก
    }
    void OpenPasswordUI()
    {
        passwordPanel.SetActive(true);
        hintPanel.SetActive(false);

        passwordInput.text = ""; //เคลียร์ช่องกรอก
        passwordInput.ActivateInputField(); // ให้พิมพ์ได้เลย

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SetPlayerMovement(false);
    }

    //Submit Password
    public void CheckPassword()
    {
        if(passwordInput.text.Trim().Equals(currentCorrectPassword, System.StringComparison.OrdinalIgnoreCase))
        {
            //ถูกต้อง
            Debug.Log("Password Correct! Load Level: " + nextLevelIndex);
            CloseUI();
            FindObjectOfType<LevelLoader>().LoadSpecificLevel(nextLevelIndex);
        }
        else
        {
            //ผิด
            Debug.Log("Password Incorrect!");
            StartCoroutine(ShakeCamera());
            passwordInput.text = ""; //เคลียร์ช่องกรอก
            StartCoroutine(ShakeUI(passwordPanel.GetComponent<RectTransform>()));

            passwordInput.ActivateInputField(); //โฟกัสช่องกรอก
        }
    }

    IEnumerator ShakeUI(RectTransform targetUI)
    {
        if (targetUI == null) yield break;

        Vector3 originalPos = targetUI.anchoredPosition; // จำตำแหน่งเดิมไว้
        float elapsed = 0f;

        while (elapsed < uiShakeDuration)
        {
            // สุ่มตำแหน่ง X, Y เล็กน้อย
            float x = Random.Range(-1f, 1f) * uiShakeIntensity;
            float y = Random.Range(-1f, 1f) * uiShakeIntensity;

            targetUI.anchoredPosition = originalPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null; // รอเฟรมถัดไป
        }

        targetUI.anchoredPosition = originalPos;
    }

    // ปิด UI ทั้งหมด
    public void CloseUI()
    {
        hintPanel.SetActive(false);
        passwordPanel.SetActive(false);

        SetPlayerMovement(true);
    }

    IEnumerator ShakeCamera()
    {
        if(noiseComponent != null)
        {
            noiseComponent.AmplitudeGain = shakeIntensity;
            yield return new WaitForSeconds(shakeDuration);
            noiseComponent.AmplitudeGain = 0f;
        }
    }
}
