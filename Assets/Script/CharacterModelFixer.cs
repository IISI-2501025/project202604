using UnityEngine;

/// <summary>
/// 角色模型診斷與自動修復工具
/// 專門處理導入的 3D 模型（如 Fox）的常見問題
/// </summary>
public class CharacterModelFixer : MonoBehaviour
{
    [Header("診斷設定")]
    [Tooltip("是否在啟動時自動修復")]
    [SerializeField] private bool autoFixOnStart = true;
    
    [Tooltip("是否顯示詳細診斷訊息")]
    [SerializeField] private bool showDebugMessages = true;
    
    [Header("修復選項")]
    [Tooltip("修復渲染問題（材質、Shader）")]
    [SerializeField] private bool fixRendering = true;
    
    [Tooltip("修復物理問題（Rigidbody 設定）")]
    [SerializeField] private bool fixPhysics = true;
    
    [Tooltip("設置動畫控制器")]
    [SerializeField] private bool setupAnimator = true;
    
    [Tooltip("自動添加缺少的組件")]
    [SerializeField] private bool addMissingComponents = true;
    
    [Header("動畫控制器")]
    [Tooltip("指定動畫控制器（可選）")]
    [SerializeField] private RuntimeAnimatorController animatorController;
    
    [Header("Fox 專用設定")]
    [Tooltip("自動尋找並應用 Fox 材質（T_Fox_BC）")]
    [SerializeField] private bool autoApplyFoxMaterial = true;
    
    [Tooltip("Fox 材質名稱")]
    [SerializeField] private string foxMaterialName = "T_Fox_BC";
    
    private void Start()
    {
        if (autoFixOnStart)
        {
            DiagnoseAndFix();
        }
    }
    
    /// <summary>
    /// 執行診斷和修復
    /// </summary>
    [ContextMenu("診斷並修復角色")]
    public void DiagnoseAndFix()
    {
        Debug.Log("═══════════════════════════════════════════════════════");
        Debug.Log("?? 角色模型診斷與修復工具");
        Debug.Log("═══════════════════════════════════════════════════════\n");
        
        // 問題 1：檢查渲染
        Debug.Log("【問題 1：沒有渲染】");
        Debug.Log("─────────────────────────────────────────────────");
        CheckAndFixRendering();
        
        Debug.Log("");
        
        // 問題 2：檢查動畫
        Debug.Log("【問題 2：沒有播放動畫】");
        Debug.Log("─────────────────────────────────────────────────");
        CheckAndFixAnimation();
        
        Debug.Log("");
        
        // 問題 3：檢查物理（會跌倒）
        Debug.Log("【問題 3：會跌倒】");
        Debug.Log("─────────────────────────────────────────────────");
        CheckAndFixPhysics();
        
        Debug.Log("\n═══════════════════════════════════════════════════════");
        Debug.Log("? 診斷完成！請查看上方的修復結果");
        Debug.Log("═══════════════════════════════════════════════════════\n");
    }
    
    /// <summary>
    /// 檢查並修復渲染問題
    /// </summary>
    private void CheckAndFixRendering()
    {
        // 檢查 Renderer
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        
        if (renderers.Length == 0)
        {
            Debug.LogError("? 沒有找到任何 Renderer 組件！");
            Debug.LogError("   → 可能原因：");
            Debug.LogError("      1. Fox 模型沒有正確導入");
            Debug.LogError("      2. 模型的子物件被刪除了");
            Debug.LogError("   → 解決方法：重新導入 Fox 模型");
            return;
        }
        
        Debug.Log($"? 找到 {renderers.Length} 個 Renderer");
        
        if (!fixRendering) return;
        
        // 檢查每個 Renderer
        int fixedCount = 0;
        foreach (Renderer renderer in renderers)
        {
            // 檢查是否啟用
            if (!renderer.enabled)
            {
                renderer.enabled = true;
                Debug.Log($"?? 已啟用 Renderer: {renderer.gameObject.name}");
                fixedCount++;
            }
            
            // 檢查材質
            if (renderer.sharedMaterial == null)
            {
                Debug.LogWarning($"?? {renderer.gameObject.name} 沒有材質");
                Debug.LogWarning("   → 需要手動指定材質");
            }
            else
            {
                // 檢查 Shader
                if (renderer.sharedMaterial.shader == null || 
                    renderer.sharedMaterial.shader.name == "Hidden/InternalErrorShader")
                {
                    Debug.LogWarning($"?? {renderer.gameObject.name} 的 Shader 有問題");
                    Debug.Log($"?? 嘗試修復 Shader...");
                    
                    // 嘗試使用標準 Shader
                    Shader standardShader = Shader.Find("Standard");
                    if (standardShader != null)
                    {
                        renderer.sharedMaterial.shader = standardShader;
                        Debug.Log($"? 已設定為 Standard Shader");
                        fixedCount++;
                    }
                }
            }
        }
        
        if (fixedCount > 0)
        {
            Debug.Log($"? 修復了 {fixedCount} 個渲染問題");
        }
        else
        {
            Debug.Log("? 渲染設定正常");
        }
    }
    
    /// <summary>
    /// 檢查並修復動畫問題
    /// </summary>
    private void CheckAndFixAnimation()
    {
        // 檢查 Animator
        Animator animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogWarning("?? 沒有 Animator 組件");
            
            if (setupAnimator && addMissingComponents)
            {
                animator = gameObject.AddComponent<Animator>();
                Debug.Log("?? 已添加 Animator 組件");
            }
            else
            {
                Debug.LogError("   → 解決方法：");
                Debug.LogError("      1. 選擇 Fox 物件");
                Debug.LogError("      2. Add Component → Animator");
                return;
            }
        }
        else
        {
            Debug.Log("? 找到 Animator 組件");
        }
        
        // 檢查 Animator Controller
        if (animator.runtimeAnimatorController == null)
        {
            Debug.LogWarning("?? Animator 沒有 Controller");
            
            if (animatorController != null && setupAnimator)
            {
                animator.runtimeAnimatorController = animatorController;
                Debug.Log("?? 已設定 Animator Controller");
            }
            else
            {
                Debug.LogError("   → 解決方法：");
                Debug.LogError("      1. 建立 Animator Controller");
                Debug.LogError("      2. 在 Inspector 指定給 Animator");
                Debug.LogError("      3. 或在此組件的 Inspector 中指定");
            }
        }
        else
        {
            Debug.Log($"? Animator Controller: {animator.runtimeAnimatorController.name}");
        }
        
        // 檢查是否有動畫片段
        if (animator.runtimeAnimatorController != null)
        {
            var clips = animator.runtimeAnimatorController.animationClips;
            if (clips.Length == 0)
            {
                Debug.LogWarning("?? Animator Controller 中沒有動畫片段");
            }
            else
            {
                Debug.Log($"? 找到 {clips.Length} 個動畫片段");
                if (showDebugMessages)
                {
                    foreach (var clip in clips)
                    {
                        Debug.Log($"   - {clip.name}");
                    }
                }
            }
        }
    }
    
    /// <summary>
    /// 檢查並修復物理問題（會跌倒）
    /// </summary>
    private void CheckAndFixPhysics()
    {
        // 檢查 Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogWarning("?? 沒有 Rigidbody 組件");
            
            if (addMissingComponents)
            {
                rb = gameObject.AddComponent<Rigidbody>();
                Debug.Log("?? 已添加 Rigidbody 組件");
            }
            else
            {
                Debug.LogError("   → 解決方法：Add Component → Rigidbody");
                return;
            }
        }
        else
        {
            Debug.Log("? 找到 Rigidbody 組件");
        }
        
        if (!fixPhysics) return;
        
        // 修復跌倒問題
        bool needsFix = false;
        
        // 1. 凍結旋轉（防止跌倒）
        if (rb.constraints != RigidbodyConstraints.FreezeRotation)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            Debug.Log("?? 已凍結旋轉（防止跌倒）");
            needsFix = true;
        }
        
        // 2. 檢查質量
        if (rb.mass < 0.1f || rb.mass > 100f)
        {
            Debug.LogWarning($"?? Rigidbody 質量異常: {rb.mass}");
            rb.mass = 1f;
            Debug.Log("?? 已設定質量為 1");
            needsFix = true;
        }
        
        // 3. 確保使用重力
        if (!rb.useGravity)
        {
            Debug.LogWarning("?? 重力被關閉");
            rb.useGravity = true;
            Debug.Log("?? 已啟用重力");
            needsFix = true;
        }
        
        // 4. 取消 IsKinematic（如果設定了）
        if (rb.isKinematic)
        {
            Debug.LogWarning("?? IsKinematic 被啟用");
            rb.isKinematic = false;
            Debug.Log("?? 已取消 IsKinematic");
            needsFix = true;
        }
        
        // 5. 檢查 Collider
        Collider collider = GetComponent<Collider>();
        if (collider == null)
        {
            Debug.LogWarning("?? 沒有 Collider，添加 Capsule Collider");
            
            if (addMissingComponents)
            {
                CapsuleCollider capsule = gameObject.AddComponent<CapsuleCollider>();
                
                // 自動調整 Collider 大小
                Renderer[] renderers = GetComponentsInChildren<Renderer>();
                if (renderers.Length > 0)
                {
                    Bounds bounds = renderers[0].bounds;
                    foreach (Renderer r in renderers)
                    {
                        bounds.Encapsulate(r.bounds);
                    }
                    
                    capsule.center = transform.InverseTransformPoint(bounds.center);
                    capsule.height = bounds.size.y;
                    capsule.radius = Mathf.Max(bounds.size.x, bounds.size.z) / 2f;
                    
                    Debug.Log($"?? 已添加並調整 Capsule Collider");
                    Debug.Log($"   高度: {capsule.height:F2}, 半徑: {capsule.radius:F2}");
                }
                else
                {
                    Debug.Log("?? 已添加 Capsule Collider（使用預設大小）");
                }
                
                needsFix = true;
            }
        }
        else
        {
            Debug.Log($"? 找到 Collider: {collider.GetType().Name}");
            
            // 確保 Collider 不是 Trigger
            if (collider.isTrigger)
            {
                Debug.LogWarning("?? Collider 設為 Trigger");
                collider.isTrigger = false;
                Debug.Log("?? 已取消 Is Trigger");
                needsFix = true;
            }
        }
        
        if (!needsFix)
        {
            Debug.Log("? 物理設定正常");
        }
        else
        {
            Debug.Log("? 已修復物理設定，應該不會跌倒了");
        }
    }
    
    /// <summary>
    /// 顯示完整資訊
    /// </summary>
    [ContextMenu("顯示完整資訊")]
    public void ShowFullInfo()
    {
        Debug.Log("\n╔═══════════════════════════════════════════════════════╗");
        Debug.Log("║            角色完整資訊                               ║");
        Debug.Log("╚═══════════════════════════════════════════════════════╝\n");
        
        Debug.Log($"物件名稱: {gameObject.name}");
        Debug.Log($"Tag: {gameObject.tag}");
        Debug.Log($"Layer: {LayerMask.LayerToName(gameObject.layer)}");
        Debug.Log($"位置: {transform.position}");
        Debug.Log($"旋轉: {transform.eulerAngles}");
        Debug.Log($"縮放: {transform.localScale}");
        
        Debug.Log("\n【組件清單】");
        Component[] components = GetComponents<Component>();
        foreach (Component comp in components)
        {
            Debug.Log($"  ? {comp.GetType().Name}");
        }
        
        Debug.Log("\n【子物件】");
        Debug.Log($"子物件數量: {transform.childCount}");
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            Debug.Log($"  - {child.name}");
        }
        
        Debug.Log("");
    }
}
