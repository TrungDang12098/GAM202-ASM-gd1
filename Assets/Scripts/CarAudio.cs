using UnityEngine;

public class CarAudio : MonoBehaviour
{
    public AudioSource engineSource;   // Kéo Audio Source vào đây
    public float minPitch = 0.8f;      // Độ cao âm thanh khi đứng yên
    public float maxPitch = 2.5f;      // Độ cao âm thanh khi chạy tối đa
    public float maxSpeed = 150f;      // Tốc độ tối đa của xe (để tính toán)

    private Rigidbody carRb;

    void Start()
    {
        carRb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Lấy tốc độ hiện tại của xe (km/h)
        // Lưu ý: Unity 6 dùng linearVelocity, bản cũ dùng velocity
        float currentSpeed = carRb.linearVelocity.magnitude * 3.6f;

        // Tính toán độ cao (Pitch) dựa trên tốc độ
        // Xe càng nhanh, Pitch càng tăng từ minPitch đến maxPitch
        float pitch = Mathf.Lerp(minPitch, maxPitch, currentSpeed / maxSpeed);

        engineSource.pitch = pitch;
    }
}