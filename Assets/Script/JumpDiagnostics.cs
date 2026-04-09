using UnityEngine;

/// <summary>
/// 跳躍功能診斷工具
/// 用於檢測為什麼移動中無法跳躍
/// </summary>
public class JumpDiagnostics : MonoBehaviour
{
    [Header("診斷設定")]
    [SerializeField] private bool enableDiagnostics = true;
    [SerializeField] private bool showOnScreenDebug = true;
    
    private PlayerController _playerController;
    private Rigidbody _rb;
    private float _lastJumpAttemptTime = -999f;
    private int _jumpAttempts = 0;
    private int _successfulJumps = 0;
    
    private void Start()
    {
        _playerController = GetComponent<PlayerController>();
        _rb = GetComponent<Rigidbody>();
        
        Debug.Log("════════════════════════════════════════════");
        Debug.Log("?? 跳躍診斷工具已啟動");
        Debug.Log("════════════════════════════════════════════");
        
        DiagnoseSetup();
    }
    
    private void Update()
    {
        if (!enableDiagnostics) return;
        
        // 檢測跳躍嘗試
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _jumpAttempts++;
            _lastJumpAttemptTime = Time.time;
            DiagnoseJumpAttempt();
        }
        
        // 檢測成功的跳躍（Y 軸速度突然增加）
        if (_rb != null && _rb.linearVelocity.y > 3f)
        {
            if (Time.time - _lastJumpAttemptTime < 0.1f)
            {
                _successfulJumps++;
                Debug.Log($"? 跳躍成功！(總計: {_successfulJumps}/{_jumpAttempts})");
            }
        }
    }
    
    private void DiagnoseSetup()
    {
        Debug.Log("\n【初始設置檢查】");
        
        // 檢查 PlayerController
        if (_playerController == null)
        {
            Debug.LogError("? 找不到 PlayerController 組件！");
        }
        else
        {
            Debug.Log("? PlayerController 存在");
        }
        
        // 檢查 Rigidbody
        if (_rb == null)
        {
            Debug.LogError("? 找不到 Rigidbody 組件！");
        }
        else
        {
            Debug.Log("? Rigidbody 存在");
            
            if (_rb.isKinematic)
            {
                Debug.LogError("? Rigidbody.IsKinematic 是 true！角色無法移動！");
                Debug.LogError("   → 解決方法：在 Inspector 中取消勾選 IsKinematic");
            }
            else
            {
                Debug.Log("? Rigidbody.IsKinematic = false (正確)");
            }
            
            if (_rb.constraints != RigidbodyConstraints.None)
            {
                Debug.LogWarning($"?? Rigidbody 有約束設定: {_rb.constraints}");
                if ((_rb.constraints & RigidbodyConstraints.FreezePositionY) != 0)
                {
                    Debug.LogError("? Y 軸位置被凍結！無法跳躍！");
                    Debug.LogError("   → 解決方法：在 Rigidbody Constraints 中取消勾選 Freeze Position Y");
                }
            }
            else
            {
                Debug.Log("? Rigidbody 沒有約束 (正確)");
            }
            
            Debug.Log($"   Mass: {_rb.mass}");
            Debug.Log($"   Use Gravity: {_rb.useGravity}");
        }
        
        // 檢查地面
        CheckGround();
    }
    
    private void DiagnoseJumpAttempt()
    {
        Debug.Log("\n╔═══════════════════════════════════════════╗");
        Debug.Log($"║   ?? 跳躍嘗試 #{_jumpAttempts}");
        Debug.Log("╚═══════════════════════════════════════════╝");
        
        // 1. 檢查輸入
        Debug.Log("【1. 輸入檢查】");
        Debug.Log("? 偵測到空白鍵按下");
        
        // 2. 檢查 Rigidbody
        Debug.Log("\n【2. Rigidbody 狀態】");
        if (_rb == null)
        {
            Debug.LogError("? Rigidbody 不存在！");
            return;
        }
        
        Debug.Log($"   當前速度: {_rb.linearVelocity}");
        Debug.Log($"   Y 軸速度: {_rb.linearVelocity.y}");
        Debug.Log($"   質量: {_rb.mass}");
        
        // 3. 檢查是否在地面
        Debug.Log("\n【3. 地面檢測】");
        CheckGround();
        
        // 4. 檢查移動狀態
        Debug.Log("\n【4. 移動狀態】");
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Debug.Log($"   水平輸入 (A/D): {h}");
        Debug.Log($"   垂直輸入 (W/S): {v}");
        
        if (h != 0 || v != 0)
        {
            Debug.Log("? 正在移動中");
        }
        else
        {
            Debug.Log("   原地不動");
        }
        
        // 5. 檢查 PlayerController 參數
        Debug.Log("\n【5. PlayerController 參數】");
        var jumpForceField = typeof(PlayerController).GetField("jumpForce",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (jumpForceField != null)
        {
            float jumpForce = (float)jumpForceField.GetValue(_playerController);
            Debug.Log($"   跳躍力度: {jumpForce}");
            
            if (jumpForce < 1f)
            {
                Debug.LogWarning("?? 跳躍力度太小！建議設為 5 以上");
            }
        }
        
        Debug.Log("════════════════════════════════════════════\n");
    }
    
    private void CheckGround()
    {
        if (_rb == null) return;
        
        // 速度檢測
        bool velocityCheck = Mathf.Abs(_rb.linearVelocity.y) < 0.01f;
        Debug.Log($"   速度檢測: {(velocityCheck ? "? 在地面上" : "? 在空中")} (Y速度: {_rb.linearVelocity.y})");
        
        // 射線檢測
        bool raycastCheck = Physics.Raycast(transform.position, Vector3.down, 0.2f);
        Debug.Log($"   射線檢測: {(raycastCheck ? "? 偵測到地面" : "? 未偵測到地面")}");
        
        if (!raycastCheck)
        {
            // 檢查附近是否有碰撞體
            RaycastHit hit;
            if (Physics.Raycast(transform.position, Vector3.down, out hit, 5f))
            {
                Debug.LogWarning($"   ?? 地面太遠！距離: {hit.distance:F2} 公尺");
                Debug.LogWarning($"      地面物件: {hit.collider.gameObject.name}");
            }
            else
            {
                Debug.LogError("   ? 附近沒有任何地面！");
                Debug.LogError("      → 請確保角色下方有地板（有 Collider 的物件）");
            }
        }
        
        // 最終判斷
        bool isGrounded = velocityCheck || raycastCheck;
        if (isGrounded)
        {
            Debug.Log("   ? 最終判斷：在地面上，可以跳躍");
        }
        else
        {
            Debug.LogError("   ? 最終判斷：不在地面上，無法跳躍");
            Debug.LogError("      → 這就是為什麼無法跳躍的原因！");
        }
    }
    
    private void OnGUI()
    {
        if (!showOnScreenDebug || !enableDiagnostics) return;
        
        GUI.Box(new Rect(10, 10, 300, 200), "跳躍診斷資訊");
        
        int y = 35;
        GUI.Label(new Rect(20, y, 280, 20), $"跳躍嘗試: {_jumpAttempts}");
        y += 25;
        GUI.Label(new Rect(20, y, 280, 20), $"成功跳躍: {_successfulJumps}");
        y += 25;
        
        if (_rb != null)
        {
            bool isGrounded = Mathf.Abs(_rb.linearVelocity.y) < 0.01f || 
                            Physics.Raycast(transform.position, Vector3.down, 0.2f);
            
            GUI.Label(new Rect(20, y, 280, 20), $"在地面上: {(isGrounded ? "是 ?" : "否 ?")}");
            y += 25;
            GUI.Label(new Rect(20, y, 280, 20), $"Y 軸速度: {_rb.linearVelocity.y:F2}");
            y += 25;
            
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            bool isMoving = h != 0 || v != 0;
            GUI.Label(new Rect(20, y, 280, 20), $"正在移動: {(isMoving ? "是 ?" : "否")}");
            y += 25;
        }
        
        GUI.Label(new Rect(20, y, 280, 20), "按空白鍵測試跳躍");
        y += 25;
        GUI.Label(new Rect(20, y, 280, 20), "查看 Console 看詳細診斷");
    }
}
