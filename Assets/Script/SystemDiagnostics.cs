using UnityEngine;

/// <summary>
/// 完整系統診斷工具
/// 檢查滑鼠控制和收集道具的所有設定
/// </summary>
public class SystemDiagnostics : MonoBehaviour
{
    [Header("診斷設定")]
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject collectible;
    [SerializeField] private bool autoFindObjects = true;
    
    private void Start()
    {
        if (autoFindObjects)
        {
            // 自動尋找物件
            if (player == null)
            {
                player = GameObject.Find("Capsule1");
                if (player == null)
                {
                    player = GameObject.FindGameObjectWithTag("Player");
                }
            }
            
            if (collectible == null)
            {
                collectible = GameObject.Find("Sphere1");
                if (collectible == null)
                {
                    Collectible col = FindObjectOfType<Collectible>();
                    if (col != null) collectible = col.gameObject;
                }
            }
        }
        
        Debug.Log("═══════════════════════════════════════════════════════");
        Debug.Log("?? 系統診斷工具已啟動");
        Debug.Log("═══════════════════════════════════════════════════════\n");
        
        DiagnoseAll();
    }
    
    [ContextMenu("執行完整診斷")]
    public void DiagnoseAll()
    {
        Debug.Log("\n╔═══════════════════════════════════════════════════════╗");
        Debug.Log("║            完整系統診斷報告                           ║");
        Debug.Log("╚═══════════════════════════════════════════════════════╝\n");
        
        DiagnoseMouseControl();
        Debug.Log("");
        DiagnoseCollectible();
        
        Debug.Log("\n═══════════════════════════════════════════════════════\n");
    }
    
    /// <summary>
    /// 診斷滑鼠控制系統
    /// </summary>
    private void DiagnoseMouseControl()
    {
        Debug.Log("【問題 1：滑鼠右鍵控制視角失效】");
        Debug.Log("─────────────────────────────────────────────────");
        
        // 檢查玩家物件
        if (player == null)
        {
            Debug.LogError("? 找不到玩家物件（Capsule1）！");
            Debug.LogError("   → 請在 Inspector 中指定 Player 物件");
            return;
        }
        
        Debug.Log($"? 找到玩家物件: {player.name}");
        
        // 檢查 MouseCameraInput
        MouseCameraInput mouseInput = player.GetComponent<MouseCameraInput>();
        if (mouseInput == null)
        {
            Debug.LogError("? 玩家沒有 MouseCameraInput 組件！");
            Debug.LogError("   → 解決方法：選擇 " + player.name + " → Add Component → MouseCameraInput");
            return;
        }
        
        Debug.Log("? 找到 MouseCameraInput 組件");
        
        // 檢查是否啟用
        if (!mouseInput.enabled)
        {
            Debug.LogError("? MouseCameraInput 組件被停用！");
            Debug.LogError("   → 解決方法：在 Inspector 中勾選組件左側的核取方塊");
            return;
        }
        
        Debug.Log("? MouseCameraInput 已啟用");
        
        // 檢查 CameraViewModes
        CameraViewModes viewModes = player.GetComponent<CameraViewModes>();
        if (viewModes == null)
        {
            Debug.LogError("? 玩家沒有 CameraViewModes 組件！");
            Debug.LogError("   → 解決方法：選擇 " + player.name + " → Add Component → CameraViewModes");
            return;
        }
        
        Debug.Log("? 找到 CameraViewModes 組件");
        
        // 檢查 Cinemachine Camera
        var cinemachineCameras = FindObjectsByType<Unity.Cinemachine.CinemachineCamera>(FindObjectsSortMode.None);
        if (cinemachineCameras.Length == 0)
        {
            Debug.LogError("? 場景中沒有 Cinemachine Camera！");
            Debug.LogError("   → 解決方法：");
            Debug.LogError("      1. 選擇 " + player.name);
            Debug.LogError("      2. 在 CameraViewModes Inspector 中");
            Debug.LogError("      3. 點擊 '立即建立/更新 Cinemachine 攝影機'");
            return;
        }
        
        Debug.Log($"? 找到 {cinemachineCameras.Length} 個 Cinemachine Camera");
        
        // 檢查是否有追蹤玩家的攝影機
        bool hasFollowCamera = false;
        foreach (var cam in cinemachineCameras)
        {
            if (cam.Follow == player.transform)
            {
                hasFollowCamera = true;
                Debug.Log($"? 攝影機 '{cam.name}' 正在追蹤 {player.name}");
                
                // 檢查 Orbital Follow
                var orbitalFollow = cam.GetComponent<Unity.Cinemachine.CinemachineOrbitalFollow>();
                if (orbitalFollow != null)
                {
                    Debug.Log("? 攝影機有 Orbital Follow 組件");
                }
                else
                {
                    Debug.LogWarning("?? 攝影機沒有 Orbital Follow 組件");
                    Debug.LogWarning("   → MouseCameraInput 會自動添加");
                }
            }
        }
        
        if (!hasFollowCamera)
        {
            Debug.LogWarning("?? 沒有攝影機追蹤玩家");
            Debug.LogWarning("   → 請確認 CameraViewModes 已正確設置");
        }
        
        // 檢查 Main Camera
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            Debug.LogError("? 場景中沒有 Main Camera！");
            return;
        }
        
        Debug.Log("? 找到 Main Camera");
        
        // 檢查 CinemachineBrain
        var brain = mainCam.GetComponent<Unity.Cinemachine.CinemachineBrain>();
        if (brain == null)
        {
            Debug.LogError("? Main Camera 沒有 CinemachineBrain！");
            Debug.LogError("   → 解決方法：");
            Debug.LogError("      1. 選擇 Main Camera");
            Debug.LogError("      2. Add Component → CinemachineBrain");
            return;
        }
        
        Debug.Log("? Main Camera 有 CinemachineBrain");
        
        // 總結
        Debug.Log("\n【滑鼠控制診斷結果】");
        Debug.Log("如果所有項目都是 ?，滑鼠控制應該可以運作");
        Debug.Log("如果有 ?，請依照提示修復");
    }
    
    /// <summary>
    /// 診斷收集道具系統
    /// </summary>
    private void DiagnoseCollectible()
    {
        Debug.Log("【問題 2：觸碰立方體但沒消失】");
        Debug.Log("─────────────────────────────────────────────────");
        
        // 檢查玩家物件
        if (player == null)
        {
            Debug.LogError("? 找不到玩家物件！");
            return;
        }
        
        Debug.Log($"? 找到玩家物件: {player.name}");
        
        // 檢查玩家 Tag
        if (player.tag != "Player")
        {
            Debug.LogError($"? 玩家的 Tag 不是 'Player'！當前 Tag: {player.tag}");
            Debug.LogError("   → 解決方法：");
            Debug.LogError("      1. 選擇 " + player.name);
            Debug.LogError("      2. Inspector 上方 Tag 下拉選單");
            Debug.LogError("      3. 選擇 'Player'");
            Debug.LogError("      ? 這是最常見的問題！");
            return;
        }
        
        Debug.Log("? 玩家 Tag 設定正確（Player）");
        
        // 檢查玩家 Collider
        Collider playerCollider = player.GetComponent<Collider>();
        if (playerCollider == null)
        {
            Debug.LogError("? 玩家沒有 Collider！");
            Debug.LogError("   → 解決方法：Add Component → Capsule Collider");
            return;
        }
        
        Debug.Log($"? 玩家有 Collider: {playerCollider.GetType().Name}");
        
        if (playerCollider.isTrigger)
        {
            Debug.LogWarning("?? 玩家的 Collider 設為 Trigger！");
            Debug.LogWarning("   → 建議取消勾選 Is Trigger");
        }
        
        // 檢查玩家 Rigidbody
        Rigidbody playerRb = player.GetComponent<Rigidbody>();
        if (playerRb == null)
        {
            Debug.LogWarning("?? 玩家沒有 Rigidbody");
            Debug.LogWarning("   → 可能影響碰撞偵測");
        }
        else
        {
            Debug.Log("? 玩家有 Rigidbody");
        }
        
        // 檢查道具物件
        if (collectible == null)
        {
            Debug.LogError("? 找不到道具物件（Sphere1/立方體）！");
            Debug.LogError("   → 請在 Inspector 中指定 Collectible 物件");
            return;
        }
        
        Debug.Log($"? 找到道具物件: {collectible.name}");
        
        // 檢查 Collectible 組件
        Collectible collectScript = collectible.GetComponent<Collectible>();
        if (collectScript == null)
        {
            Debug.LogError("? 道具沒有 Collectible 組件！");
            Debug.LogError("   → 解決方法：");
            Debug.LogError("      1. 選擇 " + collectible.name);
            Debug.LogError("      2. Add Component → Collectible");
            return;
        }
        
        Debug.Log("? 道具有 Collectible 組件");
        
        // 檢查道具 Collider
        Collider collectibleCollider = collectible.GetComponent<Collider>();
        if (collectibleCollider == null)
        {
            Debug.LogError("? 道具沒有 Collider！");
            Debug.LogError("   → Collectible 腳本會自動添加");
            return;
        }
        
        Debug.Log($"? 道具有 Collider: {collectibleCollider.GetType().Name}");
        
        // 檢查道具 Collider 是否為 Trigger
        if (!collectibleCollider.isTrigger)
        {
            Debug.LogError("? 道具的 Collider 沒有設為 Trigger！");
            Debug.LogError("   → 解決方法：");
            Debug.LogError("      1. 選擇 " + collectible.name);
            Debug.LogError("      2. Inspector 中的 Collider");
            Debug.LogError("      3. 勾選 'Is Trigger'");
            Debug.LogError("   → Collectible 腳本應該會自動設定");
            return;
        }
        
        Debug.Log("? 道具 Collider 已設為 Trigger");
        
        // 檢查道具是否有 Rigidbody（不應該有）
        Rigidbody collectibleRb = collectible.GetComponent<Rigidbody>();
        if (collectibleRb != null)
        {
            Debug.LogWarning("?? 道具有 Rigidbody！");
            Debug.LogWarning("   → 道具不需要 Rigidbody");
            Debug.LogWarning("   → 可能會導致道具掉落");
        }
        
        // 檢查 CollectibleManager
        CollectibleManager manager = FindObjectOfType<CollectibleManager>();
        if (manager == null)
        {
            Debug.LogWarning("?? 場景中沒有 CollectibleManager");
            Debug.LogWarning("   → 分數不會被記錄");
            Debug.LogWarning("   → 不影響道具消失功能");
        }
        else
        {
            Debug.Log("? 找到 CollectibleManager");
        }
        
        // 計算距離
        float distance = Vector3.Distance(player.transform.position, collectible.transform.position);
        Debug.Log($"\n當前玩家與道具的距離: {distance:F2} 公尺");
        
        if (distance > 10f)
        {
            Debug.LogWarning($"?? 距離較遠（{distance:F2}m），請移動玩家靠近道具測試");
        }
        
        // 總結
        Debug.Log("\n【收集道具診斷結果】");
        Debug.Log("如果所有項目都是 ?，觸碰應該會消失");
        Debug.Log("最常見問題：玩家 Tag 不是 'Player'");
    }
    
    private void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 300, 120), "系統診斷工具");
        
        GUI.Label(new Rect(20, 35, 280, 20), $"玩家: {(player != null ? player.name : "未找到")}");
        GUI.Label(new Rect(20, 60, 280, 20), $"道具: {(collectible != null ? collectible.name : "未找到")}");
        
        if (player != null)
        {
            GUI.Label(new Rect(20, 85, 280, 20), $"玩家 Tag: {player.tag}");
        }
        
        if (GUI.Button(new Rect(20, 105, 260, 20), "執行完整診斷"))
        {
            DiagnoseAll();
        }
    }
}
