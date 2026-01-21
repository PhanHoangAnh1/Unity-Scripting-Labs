using UnityEngine;
using UnityEngine.Events; // BẮT BUỘC PHẢI CÓ dòng này mới dùng được UnityEvent

public class DamageTrigger : MonoBehaviour
{
    // Khai báo một cái "Hộp sự kiện" để hiện ra ngoài Inspector
    public UnityEvent OnHit; 

    // Hàm này tự chạy khi bạn click chuột vào vật thể (để test cho lẹ)
    void OnMouseDown()
    {
        Debug.Log("Đã click vào mục tiêu!");
        
        // Kích hoạt tất cả những gì đã "bỏ vào hộp" ở ngoài Inspector
        // Dấu "?" để kiểm tra nếu hộp rỗng thì không làm gì
        OnHit?.Invoke();
    }
}