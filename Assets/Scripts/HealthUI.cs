using UnityEngine;
using UnityEngine.UI; // Bắt buộc để chỉnh UI

public class HealthUI : MonoBehaviour
{
    public Text healthText; // Biến chứa chữ số máu

    void OnEnable()
    {
        // Đăng ký nhận tin khi máu thay đổi
        PlayerHealth.OnHealthChanged += UpdateUI;
    }

    void OnDisable()
    {
        // Hủy đăng ký khi tắt
        PlayerHealth.OnHealthChanged -= UpdateUI;
    }

    // Hàm này chạy mỗi khi Player bị đau
    void UpdateUI(int mauMoi)
    {
        // Cập nhật chữ trên màn hình
        healthText.text = "HP: " + mauMoi;

        // Đổi màu: Máu thấp (<30) thì chữ đỏ, còn lại chữ xanh
        if (mauMoi <= 30) 
            healthText.color = Color.red;
        else 
            healthText.color = Color.green;
    }
}