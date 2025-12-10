using UnityEngine;
using System.Collections.Generic;

public class PathVisualizer : MonoBehaviour
{
    public Color lineColor = Color.yellow; // Chọn màu cho đường kẻ (Vàng cho nổi)
    public float nodeSize = 0.5f;          // Kích thước của cục tròn tại mỗi điểm

    // Hàm này đặc biệt của Unity, tự động chạy để vẽ hình trong Scene view
    void OnDrawGizmos()
    {
        Gizmos.color = lineColor;

        // Lấy danh sách tất cả các điểm con
        List<Transform> nodes = new List<Transform>();
        Transform[] pathTransforms = GetComponentsInChildren<Transform>();

        // Lọc ra các con, bỏ qua object cha
        foreach (Transform t in pathTransforms)
        {
            if (t != transform)
            {
                nodes.Add(t);
            }
        }

        // Bắt đầu vẽ
        for (int i = 0; i < nodes.Count; i++)
        {
            Vector3 currentNode = nodes[i].position;

            // 1. Vẽ cục tròn tại vị trí điểm mốc để dễ cầm kéo
            Gizmos.DrawSphere(currentNode, nodeSize);

            // 2. Vẽ đường thẳng nối điểm hiện tại với điểm trước đó
            Vector3 previousNode = Vector3.zero;

            if (i > 0)
            {
                previousNode = nodes[i - 1].position;
                Gizmos.DrawLine(previousNode, currentNode);
            }
            
        }
    }
}