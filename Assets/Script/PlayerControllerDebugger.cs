using UnityEngine;

/// <summary>
/// 玩家控制器診斷工具：幫助找出移動問題
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerControllerDebugger : MonoBehaviour
{
    private Rigidbody rb;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        CheckCommonIssues();
    }

    private void CheckCommonIssues()
    {
        Debug.Log("===== PlayerController 診斷報告 =====");
        
        // 檢查 Rigidbody
        if (rb == null)
        {
            Debug.LogError("[錯誤] 缺少 Rigidbody 組件！");
        }
        else
        {
            Debug.Log($"? Rigidbody 存在");
            
            // 檢查 IsKinematic
            if (rb.isKinematic)
            {
                Debug.LogWarning("[警告] Rigidbody.IsKinematic 為 true，角色無法被物理影響！建議設為 false");
            }
            else
            {
                Debug.Log("? IsKinematic = false (正確)");
            }
            
            // 檢查約束
            if (rb.constraints != RigidbodyConstraints.None)
            {
                Debug.Log($"[資訊] Rigidbody 約束設定: {rb.constraints}");
                if ((rb.constraints & RigidbodyConstraints.FreezePositionX) != 0)
                {
                    Debug.LogWarning("[警告] X軸位置被凍結！");
                }
                if ((rb.constraints & RigidbodyConstraints.FreezePositionZ) != 0)
                {
                    Debug.LogWarning("[警告] Z軸位置被凍結！");
                }
            }
            else
            {
                Debug.Log("? 沒有位置約束");
            }
            
            // 檢查質量
            Debug.Log($"[資訊] 質量 (Mass): {rb.mass}");
            if (rb.mass <= 0)
            {
                Debug.LogError("[錯誤] Rigidbody 質量必須大於 0！");
            }
        }
        
        // 檢查 Animator
        var animator = GetComponentInChildren<Animator>();
        if (animator != null)
        {
            Debug.Log("? Animator 存在");
        }
        else
        {
            Debug.Log("[資訊] 沒有 Animator (可選)");
        }
        
        Debug.Log("=====================================");
    }

    private void Update()
    {
        if (rb == null) return;
        
        // 即時顯示輸入與速度
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        
        if (h != 0 || v != 0)
        {
            Debug.Log($"[輸入] H: {h:F2}, V: {v:F2} | [速度] {rb.linearVelocity}");
        }
    }
}
