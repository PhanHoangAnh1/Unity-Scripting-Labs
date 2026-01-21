using UnityEngine;

public class HazardZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // Tìm script máu trên người kẻ va chạm
        PlayerHealth targetHealth = other.GetComponent<PlayerHealth>();

        if (targetHealth != null)
        {
            Debug.Log("Phát hiện mục tiêu! Tấn công!");
            // Trừ 100 máu (Chết luôn)
            targetHealth.TakeDamage(100);
        }
    }
}