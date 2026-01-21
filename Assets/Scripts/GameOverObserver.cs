using UnityEngine;

public class GameOverObserver : MonoBehaviour
{
    void OnEnable()
    {
        PlayerHealth.OnHealthChanged += CheckThuaGame;
    }

    void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= CheckThuaGame;
    }

    void CheckThuaGame(int mauHienTai)
    {
        if (mauHienTai <= 0)
        {
            Debug.Log("GAME OVER! Bạn đã hết máu. (Observer hoạt động)");
            // Có thể thêm code reload scene hoặc hiện bảng thua ở đây
            Time.timeScale = 0; // Dừng game
        }
    }
}