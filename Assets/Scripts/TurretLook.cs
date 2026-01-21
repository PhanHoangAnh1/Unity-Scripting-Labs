using UnityEngine;

public class TurretLook : MonoBehaviour
{
    public Transform target;
    public float rotationSpeed = 5f;

    // Biến này sẽ tạo ra một checkbox trong Inspector
    public bool useSmoothRotation = true; 

    void Update()
    {
        if (target == null) return;

        // 1. Xác định hướng
        Vector3 direction = target.position - transform.position;
        direction.y = 0; 

        // 2. Tính góc quay mục tiêu
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // 3. Kiểm tra chế độ để chọn cách xoay
        if (useSmoothRotation)
        {
            // CÁCH 1: Xoay từ từ (Slerp) - Mượt mà
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
        else
        {
            // CÁCH 2: Nhìn ngay lập tức (Direct) - Giật cục
            transform.rotation = targetRotation;
        }
    }
}