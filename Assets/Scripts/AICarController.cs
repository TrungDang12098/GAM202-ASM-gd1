using UnityEngine;
using System.Collections.Generic;

public class AICarController : MonoBehaviour
{
    [Header("Cài đặt chung")]
    public Transform pathContainer; // Kéo object "Path" chứa các điểm vào đây
    public float maxMotorTorque = 3000f; // Lực động cơ
    public float maxSteerAngle = 45f; // Góc lái tối đa
    public float maxBrakeTorque = 5000f; // Lực phanh khi cua gắt
    public float currentSpeed; // Tốc độ hiện tại (để xem)
    public float topSpeed = 100f; // Giới hạn tốc độ tối đa

    [Header("Bánh xe")]
    public WheelCollider FL_Wheel;
    public WheelCollider FR_Wheel;
    public WheelCollider RL_Wheel;
    public WheelCollider RR_Wheel;

    private List<Transform> nodes;
    private int currentNode = 0;

    void Start()
    {
        // Tự động tìm tất cả các điểm con trong Path
        nodes = new List<Transform>();
        Transform[] pathTransforms = pathContainer.GetComponentsInChildren<Transform>();

        foreach (Transform t in pathTransforms)
        {
            if (t != pathContainer.transform) // Loại bỏ chính cái vỏ bọc
            {
                nodes.Add(t);
            }
        }
    }

    void FixedUpdate()
    {
        ApplySteer();
        Drive();
        CheckWaypointDistance();
    }

    void ApplySteer()
    {
        // Tính vị trí điểm mốc tương đối so với xe
        Vector3 relativeVector = transform.InverseTransformPoint(nodes[currentNode].position);

        // Tính góc lái: Nếu điểm ở bên trái (-x) thì lái trái, bên phải (+x) thì lái phải
        float newSteer = (relativeVector.x / relativeVector.magnitude) * maxSteerAngle;

        FL_Wheel.steerAngle = newSteer;
        FR_Wheel.steerAngle = newSteer;
    }

    void Drive()
    {
        currentSpeed = GetComponent<Rigidbody>().linearVelocity.magnitude * 3.6f; // km/h

        // Nếu đi đúng hướng thì tăng tốc
        if (currentSpeed < topSpeed)
        {
            FL_Wheel.motorTorque = maxMotorTorque;
            FR_Wheel.motorTorque = maxMotorTorque;
        }
        else
        {
            FL_Wheel.motorTorque = 0;
            FR_Wheel.motorTorque = 0;
        }

        // (Nâng cao) Tự động phanh nếu đang cua gắt
        // Nếu góc lái > 20 độ thì phanh nhẹ
        if (Mathf.Abs(FL_Wheel.steerAngle) > 20)
        {
            RL_Wheel.brakeTorque = maxBrakeTorque / 2;
            RR_Wheel.brakeTorque = maxBrakeTorque / 2;
        }
        else
        {
            RL_Wheel.brakeTorque = 0;
            RR_Wheel.brakeTorque = 0;
        }
    }

    void CheckWaypointDistance()
    {
        // Nếu khoảng cách đến điểm hiện tại nhỏ hơn 5m
        if (Vector3.Distance(transform.position, nodes[currentNode].position) < 5f)
        {
            // Kiểm tra xem đây có phải là điểm cuối cùng không
            if (currentNode == nodes.Count - 1)
            {
                // XE ĐÃ VỀ ĐÍCH -> DỪNG LẠI
                StopCar();
            }
            else
            {
                // Chưa về đích -> Đi tiếp điểm sau
                currentNode++;
            }
        }
    }

    // Viết thêm hàm này vào cuối file để xử lý dừng xe
    void StopCar()
    {
        FL_Wheel.motorTorque = 0;
        FR_Wheel.motorTorque = 0;

        // Phanh chết cứng lại
        RL_Wheel.brakeTorque = Mathf.Infinity;
        RR_Wheel.brakeTorque = Mathf.Infinity;
        FL_Wheel.brakeTorque = Mathf.Infinity;
        FR_Wheel.brakeTorque = Mathf.Infinity;

        // Tắt script này đi để xe không tự lái nữa
        this.enabled = false;
    }
}