using UnityEngine;

public class AngleWatcher : MonoBehaviour
{
    public Transform target; // Mục tiêu để tính góc

    void OnGUI()
    {
        if (target == null) return;

        // 1. Tính hướng từ mình đến mục tiêu
        Vector3 targetDir = target.position - transform.position;

        // 2. Tính góc có dấu (Signed Angle)
        // - transform.forward: Hướng trước mặt của mình
        // - targetDir: Hướng của kẻ địch
        // - Vector3.up: Trục xoay (trục Y hướng lên trời)
        float angle = Vector3.SignedAngle(transform.forward, targetDir, Vector3.up);

        // --- PHẦN HIỂN THỊ UI (Để chụp ảnh) ---
        
        // Tạo style chữ cho to và rõ
        GUIStyle style = new GUIStyle();
        style.fontSize = 40; // Cỡ chữ to
        style.normal.textColor = Color.yellow; // Màu chữ vàng

        // Nếu góc dương (bên phải) thì thêm chữ "Phải", âm thì "Trái"
        string side = angle > 0 ? "Bên PHẢI" : "Bên TRÁI";
        
        // Vẽ chữ lên màn hình
        GUI.Label(new Rect(50, 50, 500, 100), $"Góc: {angle:F2} ({side})", style);
    }
}