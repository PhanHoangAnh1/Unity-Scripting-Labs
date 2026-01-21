using UnityEngine;
using System; // Bắt buộc để dùng Action

public class PlayerHealth : MonoBehaviour
{
    // 1. GIỮ LẠI SỰ KIỆN CHO UI (Lúc nãy bị thiếu dòng này)
    public static event Action<int> OnHealthChanged;

    public int maxHealth = 100;
    private int currentHealth;

    // Biến chứa loa
    private AudioSource boomSound;

    void Start()
    {
        currentHealth = maxHealth;
        boomSound = GetComponent<AudioSource>(); // Tự tìm cái loa trên người
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        // 2. Báo tin cho UI cập nhật thanh máu (Quan trọng!)
        OnHealthChanged?.Invoke(currentHealth);

        Debug.Log("Đang bị đau! Máu còn: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("BÙM! Game Over");

        // Phát tiếng nổ
        if (boomSound != null)
        {
            boomSound.PlayOneShot(boomSound.clip);
        }

        // Ẩn nhân vật đi (nhưng không xóa ngay để còn nghe tiếng)
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;

        // Xóa hoàn toàn sau 1 giây
        Destroy(gameObject, 1f);
    }
}