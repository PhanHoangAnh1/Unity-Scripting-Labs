using UnityEngine;

public class LifecycleLogger : MonoBehaviour
{
    void Awake() => Debug.Log("1. Awake: Gọi ngay khi khởi tạo (dù script chưa enable)");
    
    void OnEnable() => Debug.Log("2. OnEnable: Gọi mỗi khi GameObject/Script được bật");
    
    void Start() => Debug.Log("3. Start: Gọi trước frame đầu tiên (chỉ 1 lần)");

    void FixedUpdate() 
    {
        // Log này sẽ chạy rất nhiều, cẩn thận spam console
        // Debug.Log("FixedUpdate: Gọi theo chu kỳ vật lý cố định (0.02s)"); 
    }

    void Update() 
    { 
        // Debug.Log("Update: Gọi mỗi frame (theo FPS)"); 
    }

    void LateUpdate() 
    {
        // Debug.Log("LateUpdate: Gọi sau khi Update xong"); 
    }

    void OnDisable() => Debug.Log("4. OnDisable: Gọi khi tắt GameObject/Script");
    
    void OnDestroy() => Debug.Log("5. OnDestroy: Gọi khi Object bị xóa hoàn toàn");
}