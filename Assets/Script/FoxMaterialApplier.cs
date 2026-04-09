using UnityEngine;

/// <summary>
/// Fox 材質應用工具
/// 自動尋找並應用 T_Fox_BC 材質到 Fox 模型
/// </summary>
public class FoxMaterialApplier : MonoBehaviour
{
    [Header("材質設定")]
    [Tooltip("Fox 材質名稱")]
    [SerializeField] private string foxMaterialName = "T_Fox_BC";
    
    [Tooltip("直接指定 Fox 材質（可選）")]
    [SerializeField] private Material foxMaterial;
    
    [Tooltip("啟動時自動應用材質")]
    [SerializeField] private bool applyOnStart = true;
    
    [Header("進階選項")]
    [Tooltip("覆蓋現有材質")]
    [SerializeField] private bool overrideExistingMaterial = false;
    
    [Tooltip("顯示詳細訊息")]
    [SerializeField] private bool showDebugMessages = true;
    
    private void Start()
    {
        if (applyOnStart)
        {
            ApplyFoxMaterial();
        }
    }
    
    /// <summary>
    /// 應用 Fox 材質
    /// </summary>
    [ContextMenu("應用 Fox 材質")]
    public void ApplyFoxMaterial()
    {
        Debug.Log("═══════════════════════════════════════════════════════");
        Debug.Log("?? Fox 材質應用工具");
        Debug.Log("═══════════════════════════════════════════════════════\n");
        
        // 1. 尋找或使用指定的材質
        Material targetMaterial = foxMaterial;
        
        if (targetMaterial == null)
        {
            Debug.Log($"?? 正在尋找 Fox 材質: {foxMaterialName}...");
            targetMaterial = FindFoxMaterial();
        }
        
        if (targetMaterial == null)
        {
            Debug.LogError("? 找不到 Fox 材質！");
            Debug.LogError("\n【解決方法】：");
            Debug.LogError("方法 A：手動指定材質");
            Debug.LogError("  1. 選擇 Fox 物件");
            Debug.LogError("  2. 在 Inspector 找到 FoxMaterialApplier");
            Debug.LogError("  3. 將 T_Fox_BC 拖到 'Fox Material' 欄位");
            Debug.LogError("  4. 點擊右鍵 → 應用 Fox 材質");
            Debug.LogError("");
            Debug.LogError("方法 B：手動設定材質");
            Debug.LogError("  1. 展開 Fox 物件（Hierarchy 中點擊左側箭頭）");
            Debug.LogError("  2. 選擇子物件（通常是 Fox_mesh 或類似名稱）");
            Debug.LogError("  3. 在 Project 中找到 T_Fox_BC");
            Debug.LogError("  4. 拖到 Inspector 的 Material 欄位");
            Debug.LogError("");
            Debug.LogError("方法 C：確認材質位置");
            Debug.LogError("  1. 在 Project 中搜尋 'T_Fox_BC'");
            Debug.LogError("  2. 確認材質檔案存在");
            Debug.LogError("  3. 如果不存在，重新導入 Fox 模型");
            return;
        }
        
        Debug.Log($"? 使用材質: {targetMaterial.name}");
        
        // 2. 尋找所有 Renderer
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        
        if (renderers.Length == 0)
        {
            Debug.LogError("? Fox 沒有 Renderer 組件！");
            Debug.LogError("   → 可能 Fox 模型沒有正確導入");
            return;
        }
        
        Debug.Log($"? 找到 {renderers.Length} 個 Renderer");
        
        // 3. 應用材質
        int appliedCount = 0;
        int skippedCount = 0;
        
        foreach (Renderer renderer in renderers)
        {
            if (renderer.sharedMaterial == null)
            {
                renderer.sharedMaterial = targetMaterial;
                Debug.Log($"?? 已應用材質到: {renderer.gameObject.name}（沒有材質）");
                appliedCount++;
            }
            else if (renderer.sharedMaterial.shader == null || 
                     renderer.sharedMaterial.shader.name == "Hidden/InternalErrorShader")
            {
                renderer.sharedMaterial = targetMaterial;
                Debug.Log($"?? 已應用材質到: {renderer.gameObject.name}（Shader 錯誤）");
                appliedCount++;
            }
            else if (overrideExistingMaterial)
            {
                string oldMaterial = renderer.sharedMaterial.name;
                renderer.sharedMaterial = targetMaterial;
                Debug.Log($"?? 已替換材質: {renderer.gameObject.name}");
                Debug.Log($"   舊材質: {oldMaterial} → 新材質: {targetMaterial.name}");
                appliedCount++;
            }
            else
            {
                if (showDebugMessages)
                {
                    Debug.Log($"?? 略過 {renderer.gameObject.name}（已有材質: {renderer.sharedMaterial.name}）");
                }
                skippedCount++;
            }
        }
        
        // 4. 總結
        Debug.Log("\n【結果總結】");
        Debug.Log($"? 成功應用: {appliedCount} 個");
        if (skippedCount > 0)
        {
            Debug.Log($"?? 略過: {skippedCount} 個（已有材質）");
            Debug.Log($"   → 如果要強制替換，勾選 'Override Existing Material'");
        }
        
        if (appliedCount > 0)
        {
            Debug.Log("\n?? Fox 材質應用成功！");
            Debug.Log("   → 現在應該可以看到 Fox 了");
        }
        
        Debug.Log("═══════════════════════════════════════════════════════\n");
    }
    
    /// <summary>
    /// 尋找 Fox 材質
    /// </summary>
    private Material FindFoxMaterial()
    {
        // 方法 1：搜尋所有載入的材質
        Material[] allMaterials = Resources.FindObjectsOfTypeAll<Material>();
        foreach (Material mat in allMaterials)
        {
            if (mat.name == foxMaterialName || mat.name.Contains(foxMaterialName))
            {
                // 排除 Unity 內部材質
                if (!mat.name.Contains("Hidden") && !mat.name.Contains("Default"))
                {
                    Debug.Log($"? 找到材質: {mat.name}");
                    return mat;
                }
            }
        }
        
        // 方法 2：從 Resources 資料夾載入
        Material resourceMaterial = Resources.Load<Material>(foxMaterialName);
        if (resourceMaterial != null)
        {
            Debug.Log($"? 從 Resources 載入: {foxMaterialName}");
            return resourceMaterial;
        }
        
        // 方法 3：嘗試各種可能的路徑
        string[] possiblePaths = new string[]
        {
            "Materials/" + foxMaterialName,
            "Fox/Materials/" + foxMaterialName,
            "Models/Fox/" + foxMaterialName,
            foxMaterialName
        };
        
        foreach (string path in possiblePaths)
        {
            Material mat = Resources.Load<Material>(path);
            if (mat != null)
            {
                Debug.Log($"? 從路徑載入: {path}");
                return mat;
            }
        }
        
        Debug.LogWarning($"?? 無法自動找到材質: {foxMaterialName}");
        return null;
    }
    
    /// <summary>
    /// 顯示當前狀態
    /// </summary>
    [ContextMenu("顯示材質狀態")]
    public void ShowMaterialStatus()
    {
        Debug.Log("\n╔═══════════════════════════════════════════════════════╗");
        Debug.Log("║            Fox 材質狀態                               ║");
        Debug.Log("╚═══════════════════════════════════════════════════════╝\n");
        
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        
        if (renderers.Length == 0)
        {
            Debug.LogWarning("?? 沒有找到 Renderer");
            return;
        }
        
        Debug.Log($"Renderer 數量: {renderers.Length}\n");
        
        foreach (Renderer renderer in renderers)
        {
            Debug.Log($"【{renderer.gameObject.name}】");
            Debug.Log($"  啟用: {renderer.enabled}");
            
            if (renderer.sharedMaterial != null)
            {
                Debug.Log($"  材質: {renderer.sharedMaterial.name}");
                if (renderer.sharedMaterial.shader != null)
                {
                    Debug.Log($"  Shader: {renderer.sharedMaterial.shader.name}");
                }
                else
                {
                    Debug.LogWarning($"  ?? Shader 為 null");
                }
            }
            else
            {
                Debug.LogWarning($"  ?? 沒有材質");
            }
            
            Debug.Log("");
        }
    }
    
    /// <summary>
    /// 列出所有可用的材質
    /// </summary>
    [ContextMenu("列出所有材質")]
    public void ListAllMaterials()
    {
        Debug.Log("\n╔═══════════════════════════════════════════════════════╗");
        Debug.Log("║            所有可用材質                               ║");
        Debug.Log("╚═══════════════════════════════════════════════════════╝\n");
        
        Material[] allMaterials = Resources.FindObjectsOfTypeAll<Material>();
        int count = 0;
        
        foreach (Material mat in allMaterials)
        {
            // 排除 Unity 內部材質
            if (!mat.name.Contains("Hidden") && !mat.name.Contains("Default-"))
            {
                Debug.Log($"{++count}. {mat.name}");
                
                // 特別標記 Fox 相關材質
                if (mat.name.Contains("Fox") || mat.name.Contains("fox"))
                {
                    Debug.Log($"   ? Fox 相關材質！");
                }
            }
        }
        
        Debug.Log($"\n總共找到 {count} 個材質");
        Debug.Log("");
    }
}
