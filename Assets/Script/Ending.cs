using UnityEngine;
using System.Collections;

public class Ending : MonoBehaviour
{
    public GameObject endingCanvas;
    public GameObject questionPanel;
    public GameObject hopelessPanel;

    private PlayerController player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // ปิด UI ทั้งหมดไว้ก่อนตอนเริ่มฉาก
        if (endingCanvas != null) endingCanvas.SetActive(false);
        if (questionPanel != null) questionPanel.SetActive(false);
        if (hopelessPanel != null) hopelessPanel.SetActive(false);

        player = FindObjectOfType<PlayerController>();
    }

    public void ShowEndingUI()
    {
        if (endingCanvas != null) endingCanvas.SetActive(true);
        if (questionPanel != null) questionPanel.SetActive(true);
        if (hopelessPanel != null) hopelessPanel.SetActive(false);

        // หาตัวผู้เล่นและสั่งให้หยุดเดิน
        if (player == null) player = FindObjectOfType<PlayerController>();
        if (player != null) player.canMove = false;

        // ปลดล็อคเมาส์ให้ผู้เล่นคลิกปุ่มได้
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnNotReadyClicked()
    {
        ReturnToLevel1();
    }

    public void OnEscapeClicked()
    {
        StartCoroutine(EscapeSequence());
    }

    private IEnumerator EscapeSequence()
    {
        if (questionPanel != null) questionPanel.SetActive(false);
        if (hopelessPanel != null) hopelessPanel.SetActive(true);

        yield return new WaitForSeconds(3f);

        ReturnToLevel1();
    }

    private void ReturnToLevel1()
    {
        if (player != null) player.canMove = true;
        if (endingCanvas != null) endingCanvas.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetToLevel1();
        }
    }
}
