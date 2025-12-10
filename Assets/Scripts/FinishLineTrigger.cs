using UnityEngine;
using TMPro; // Nếu bạn dùng TextMeshPro

public class FinishLineTrigger : MonoBehaviour
{
    // Kéo đối tượng chữ "CHIẾN THẮNG" (WinText) vào đây trong Inspector
    public GameObject winUIObject;

    // Đảm bảo chữ tắt khi game khởi động
    void Start()
    {
        if (winUIObject != null)
        {
            winUIObject.SetActive(false);
        }
    }

    // Hàm này tự động gọi khi có vật thể đi xuyên qua Box Collider (Is Trigger)
    private void OnTriggerEnter(Collider other)
    {
        // Thử kiểm tra Tag của vật thể gốc (Top-level object)
        if (other.transform.root.CompareTag("Player"))
        {
            HandleVictory();
        }
    }

    void HandleVictory()
    {
        Debug.Log("Xe da ve dich - Chien Thang!");

        // 1. Hien thi bang chien thang
        if (winUIObject != null)
        {
            winUIObject.SetActive(true);
        }

        // 2. DUNG GAME LAI
        // Đặt Time.timeScale = 0 sẽ làm mọi chuyển động và vật lý dừng lại
        Time.timeScale = 0f;

        // *Chú ý: Để chơi lại, bạn cần code để Time.timeScale trở về 1f*
    }

}