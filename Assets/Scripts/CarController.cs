using UnityEngine;

public class CarController : MonoBehaviour
{

    public WheelCollider frontRightWheelCollider;
    public WheelCollider backRightWheelCollider;
    public WheelCollider frontLeftWheelCollider;
    public WheelCollider backLeftWheelCollider;

    public Transform frontRightWheelTransform;
    public Transform backRightWheelTransform;
    public Transform frontLeftWheelTransform;
    public Transform backLeftWheelTransform;

    // --- Cấu hình Xe ---
    public float maxSteerAngle = 30f; // Góc lái tối đa
    public float motorForce = 500f;    // Lực động cơ tối đa
    public float brakeForce = 3000f;   // Lực phanh tối đa

    // --- Biến Đầu vào ---
    private float horizontalInput;
    private float verticalInput;
    private float currentSteerAngle;
    private float currentBrakeForce;


    void Start()
    {
        // Khởi tạo nếu cần
    }

    void FixedUpdate()
    {
        GetInput();
        MotorForce(); // Lực động cơ và phanh
        SteerForce(); // Lực lái
        //UpdateWheels(); // Xoay hình ảnh 3D
    }

    void GetInput()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        // Gán lực phanh nếu người dùng nhấn Space
        currentBrakeForce = Input.GetKey(KeyCode.Space) ? brakeForce : 0f;
    }

    void MotorForce()
    {
        // Áp dụng lực động cơ (Motor Torque)
        frontRightWheelCollider.motorTorque = verticalInput * motorForce;
        frontLeftWheelCollider.motorTorque = verticalInput * motorForce;

        // Áp dụng lực phanh (Brake Torque)
        ApplyBraking();
    }

    void ApplyBraking()
    {
        frontRightWheelCollider.brakeTorque = currentBrakeForce;
        frontLeftWheelCollider.brakeTorque = currentBrakeForce;
        backRightWheelCollider.brakeTorque = currentBrakeForce;
        backLeftWheelCollider.brakeTorque = currentBrakeForce;

        // Thêm phanh tự động khi người dùng không nhấn ga/phanh (tùy chọn)
        // if (verticalInput == 0)
        // {
        //     frontRightWheelCollider.brakeTorque = 100f; // Lực cản nhỏ
        // }
    }

    void SteerForce()
    {
        // Tính toán góc lái và áp dụng cho bánh trước
        currentSteerAngle = horizontalInput * maxSteerAngle;
        frontRightWheelCollider.steerAngle = currentSteerAngle;
        frontLeftWheelCollider.steerAngle = currentSteerAngle;
    }

    // Phần này đã đúng, dùng để xoay hình ảnh bánh xe 3D
    //void UpdateWheels()
    //{
    //    RotateWheel(frontRightWheelCollider, frontRightWheelTransform);
    //    RotateWheel(backRightWheelCollider, backRightWheelTransform);
    //    RotateWheel(frontLeftWheelCollider, frontLeftWheelTransform);
    //    RotateWheel(backLeftWheelCollider, backLeftWheelTransform);
    //}

    void RotateWheel(WheelCollider wheelCollider, Transform transform)
    {
        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);

        transform.position = pos;
        transform.rotation = rot;
    }
}