using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private Vector3 moveDirection;

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal"); // A/D hoặc Mũi tên trái/phải
        float v = Input.GetAxisRaw("Vertical");   // W/S hoặc Mũi tên lên/xuống

        // Tạo vector hướng đi
        moveDirection = new Vector3(h, 0, v);

        // QUAN TRỌNG: Normalize để khi đi chéo (W+D) tốc độ không bị nhanh hơn
        // Nếu không normalize: độ dài vector chéo là căn bậc 2 của (1^2 + 1^2) ~= 1.41 (nhanh hơn 41%)
        if (moveDirection.magnitude > 1) 
        {
            moveDirection.Normalize();
        }

        // Di chuyển
        transform.Translate(moveDirection * speed * Time.deltaTime);
    }

    // Vẽ Gizmos để debug hướng (Yêu cầu đề bài)
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        // Vẽ tia từ vị trí nhân vật hướng ra theo hướng di chuyển
        Gizmos.DrawRay(transform.position, moveDirection * 2); 
    }
}