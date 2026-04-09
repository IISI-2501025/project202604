using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 完整的渲染問題診斷工具
/// 檢查所有可能導致物件無法渲染的原因
/// </summary>
public class RenderingDiagnostics : MonoBehaviour
{
    [Header("診斷設定")]
    [Tooltip("自動診斷場景中所有物件")]
    [SerializeField] private bool diagnoseAllObjects = true;
    
    [Tooltip("顯示詳細訊息")]
    [SerializeField] private bool showDetailedMessages = true;
    
    [Header("自動修復")]
    [Tooltip("自動修復發現的問題")]
    [SerializeField] private bool autoFix = true;
    
    private int totalObjects = 0;
    private int visibleObjects = 0;
    private int invisibleObjects = 0;
    private int fixedObjects = 0;
    
    private void Start()
    {
        Debug.Log("═══════════════════════════════════════════════════════");
        Debug.Log("?? 渲染診斷工具已啟動");
        Debug.Log("═══════════════════════════════════════════════════════\n");
        
        DiagnoseScene();
    }
    
    /// <summary>
    /// 診斷整個場景
    /// </summary>
    [ContextMenu("診斷場景渲染問題")]
    public void DiagnoseScene()
    {
        totalObjects = 0;
        visibleObjects = 0;
        invisibleObjects = 0;
        fixedObjects = 0;
        
        Debug.Log("\n╔═══════════════════════════════════════════════════════╗");
        Debug.Log("║            場景渲染診斷報告                           ║");
        Debug.Log("╚═══════════════════════════════════════════════════════╝\n");
        
        // 1. 檢查攝影機
        Debug.Log("【1. 攝影機檢查】");
        Debug.Log("─────────────────────────────────────────────────");
        CheckCameras();
        
        Debug.Log("");
        
        // 2. 檢查光源
        Debug.Log("【2. 光源檢查】");
        Debug.Log("─────────────────────────────────────────────────");
        CheckLights();
        
        Debug.Log("");
        
        // 3. 檢查所有 Renderer
        Debug.Log("【3. 物件渲染檢查】");
        Debug.Log("─────────────────────────────────────────────────");
        CheckAllRenderers();
        
        Debug.Log("");
        
        // 4. 檢查 Render Pipeline
        Debug.Log("【4. 渲染管線檢查】");
        Debug.Log("─────────────────────────────────────────────────");
        CheckRenderPipeline();
        
        Debug.Log("");
        
        // 5. 檢查專案設定
        Debug.Log("【5. 專案設定檢查】");
        Debug.Log("─────────────────────────────────────────────────");
        CheckProjectSettings();
        
        // 總結
        Debug.Log("\n╔═══════════════════════════════════════════════════════╗");
        Debug.Log("║            診斷總結                                   ║");
        Debug.Log("╚═══════════════════════════════════════════════════════╝");
        Debug.Log($"總物件數: {totalObjects}");
        Debug.Log($"可見物件: {visibleObjects}");
        Debug.Log($"不可見物件: {invisibleObjects}");
        if (autoFix)
        {
            Debug.Log($"已修復: {fixedObjects} 個");
        }
        
        if (invisibleObjects == 0)
        {
            Debug.Log("\n? 所有物件都可以正常渲染！");
        }
        else
        {
            Debug.LogWarning($"\n?? 有 {invisibleObjects} 個物件無法渲染");
            Debug.LogWarning("請查看上方的詳細診斷訊息");
        }
        
        Debug.Log("═══════════════════════════════════════════════════════\n");
    }
    
    /// <summary>
    /// 檢查攝影機
    /// </summary>
    private void CheckCameras()
    {
        Camera[] cameras = FindObjectsOfType<Camera>();
        
        if (cameras.Length == 0)
        {
            Debug.LogError("? 場景中沒有攝影機！");
            Debug.LogError("   → 解決方法：");
            Debug.LogError("      GameObject → Camera");
            return;
        }
        
        Debug.Log($"? 找到 {cameras.Length} 個攝影機");
        
        // 檢查主攝影機
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("? 沒有主攝影機（Main Camera）！");
            Debug.LogError("   → 解決方法：");
            Debug.LogError("      1. 選擇一個攝影機");
            Debug.LogError("      2. Tag 設為 'MainCamera'");
            
            // 自動修復
            if (autoFix && cameras.Length > 0)
            {
                cameras[0].tag = "MainCamera";
                Debug.Log($"?? 已設定 {cameras[0].name} 為主攝影機");
                fixedObjects++;
            }
        }
        else
        {
            Debug.Log($"? 主攝影機: {mainCamera.name}");
            
            // 檢查攝影機設定
            if (!mainCamera.enabled)
            {
                Debug.LogError($"? 主攝影機被停用！");
                if (autoFix)
                {
                    mainCamera.enabled = true;
                    Debug.Log("?? 已啟用主攝影機");
                    fixedObjects++;
                }
            }
            
            // 檢查 Clear Flags
            if (mainCamera.clearFlags == CameraClearFlags.Nothing)
            {
                Debug.LogWarning("?? 攝影機 Clear Flags 設為 Nothing");
                Debug.LogWarning("   → 建議改為 Skybox 或 Solid Color");
                if (autoFix)
                {
                    mainCamera.clearFlags = CameraClearFlags.Skybox;
                    Debug.Log("?? 已改為 Skybox");
                    fixedObjects++;
                }
            }
            
            // 檢查 Culling Mask
            if (mainCamera.cullingMask == 0)
            {
                Debug.LogError("? 攝影機的 Culling Mask 為 0（不渲染任何層級）");
                if (autoFix)
                {
                    mainCamera.cullingMask = -1; // 渲染所有層級
                    Debug.Log("?? 已設定為渲染所有層級");
                    fixedObjects++;
                }
            }
            
            // 檢查位置
            Debug.Log($"   位置: {mainCamera.transform.position}");
            Debug.Log($"   旋轉: {mainCamera.transform.eulerAngles}");
            Debug.Log($"   視野: {mainCamera.fieldOfView}");
            Debug.Log($"   遠剪裁面: {mainCamera.farClipPlane}");
        }
    }
    
    /// <summary>
    /// 檢查光源
    /// </summary>
    private void CheckLights()
    {
        Light[] lights = FindObjectsOfType<Light>();
        
        if (lights.Length == 0)
        {
            Debug.LogWarning("?? 場景中沒有光源！");
            Debug.LogWarning("   → 物件可能會顯示全黑");
            Debug.LogWarning("   → 解決方法：");
            Debug.LogWarning("      GameObject → Light → Directional Light");
            
            // 自動修復：建立方向光
            if (autoFix)
            {
                GameObject lightObj = new GameObject("Directional Light");
                Light light = lightObj.AddComponent<Light>();
                light.type = LightType.Directional;
                light.transform.rotation = Quaternion.Euler(50, -30, 0);
                Debug.Log("?? 已建立方向光");
                fixedObjects++;
            }
        }
        else
        {
            Debug.Log($"? 找到 {lights.Length} 個光源");
            
            int enabledLights = 0;
            foreach (Light light in lights)
            {
                if (light.enabled)
                {
                    enabledLights++;
                    if (showDetailedMessages)
                    {
                        Debug.Log($"   - {light.name}: {light.type}, 強度: {light.intensity}");
                    }
                }
                else
                {
                    Debug.LogWarning($"?? 光源被停用: {light.name}");
                    if (autoFix)
                    {
                        light.enabled = true;
                        Debug.Log($"?? 已啟用光源: {light.name}");
                        fixedObjects++;
                    }
                }
            }
            
            if (enabledLights == 0)
            {
                Debug.LogWarning("?? 所有光源都被停用！");
            }
        }
    }
    
    /// <summary>
    /// 檢查所有 Renderer
    /// </summary>
    private void CheckAllRenderers()
    {
        Renderer[] allRenderers = FindObjectsOfType<Renderer>(true); // 包含停用的
        
        if (allRenderers.Length == 0)
        {
            Debug.LogError("? 場景中沒有任何 Renderer！");
            Debug.LogError("   → 場景中可能沒有 3D 物件");
            return;
        }
        
        Debug.Log($"找到 {allRenderers.Length} 個 Renderer");
        Debug.Log("");
        
        foreach (Renderer renderer in allRenderers)
        {
            totalObjects++;
            bool isVisible = CheckRenderer(renderer);
            
            if (isVisible)
            {
                visibleObjects++;
            }
            else
            {
                invisibleObjects++;
            }
        }
    }
    
    /// <summary>
    /// 檢查單個 Renderer
    /// </summary>
    private bool CheckRenderer(Renderer renderer)
    {
        bool hasIssues = false;
        string objectName = GetFullPath(renderer.transform);
        
        if (showDetailedMessages)
        {
            Debug.Log($"【{objectName}】");
        }
        
        // 1. 檢查是否啟用
        if (!renderer.enabled)
        {
            Debug.LogWarning($"? {objectName} - Renderer 被停用");
            hasIssues = true;
            
            if (autoFix)
            {
                renderer.enabled = true;
                Debug.Log($"?? 已啟用 Renderer");
                fixedObjects++;
                hasIssues = false;
            }
        }
        
        // 2. 檢查 GameObject 是否啟用
        if (!renderer.gameObject.activeInHierarchy)
        {
            Debug.LogWarning($"? {objectName} - GameObject 被停用");
            hasIssues = true;
            
            if (autoFix)
            {
                renderer.gameObject.SetActive(true);
                Debug.Log($"?? 已啟用 GameObject");
                fixedObjects++;
                hasIssues = false;
            }
        }
        
        // 3. 檢查材質
        if (renderer.sharedMaterial == null)
        {
            Debug.LogWarning($"? {objectName} - 沒有材質");
            hasIssues = true;
            
            if (autoFix)
            {
                // 建立預設材質
                Material defaultMat = new Material(Shader.Find("Standard"));
                defaultMat.color = Color.white;
                renderer.sharedMaterial = defaultMat;
                Debug.Log($"?? 已建立預設材質");
                fixedObjects++;
                hasIssues = false;
            }
        }
        else
        {
            // 檢查 Shader
            if (renderer.sharedMaterial.shader == null)
            {
                Debug.LogWarning($"? {objectName} - Shader 為 null");
                hasIssues = true;
                
                if (autoFix)
                {
                    renderer.sharedMaterial.shader = Shader.Find("Standard");
                    Debug.Log($"?? 已設定為 Standard Shader");
                    fixedObjects++;
                    hasIssues = false;
                }
            }
            else if (renderer.sharedMaterial.shader.name == "Hidden/InternalErrorShader")
            {
                Debug.LogWarning($"? {objectName} - Shader 錯誤（粉紅色）");
                hasIssues = true;
                
                if (autoFix)
                {
                    renderer.sharedMaterial.shader = Shader.Find("Standard");
                    Debug.Log($"?? 已修復 Shader");
                    fixedObjects++;
                    hasIssues = false;
                }
            }
        }
        
        // 4. 檢查 Layer
        if (renderer.gameObject.layer == 0) // Default layer
        {
            // OK
        }
        
        // 5. 檢查是否在攝影機視野內
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            Plane[] planes = GeometryUtility.CalculateFrustumPlanes(mainCam);
            if (!GeometryUtility.TestPlanesAABB(planes, renderer.bounds))
            {
                if (showDetailedMessages)
                {
                    Debug.LogWarning($"?? {objectName} - 不在攝影機視野內");
                    Debug.LogWarning($"   物件位置: {renderer.transform.position}");
                    Debug.LogWarning($"   攝影機位置: {mainCam.transform.position}");
                }
            }
        }
        
        if (showDetailedMessages && !hasIssues)
        {
            Debug.Log($"? {objectName} - 正常");
        }
        
        if (showDetailedMessages)
        {
            Debug.Log("");
        }
        
        return !hasIssues;
    }
    
    /// <summary>
    /// 檢查渲染管線
    /// </summary>
    private void CheckRenderPipeline()
    {
        var currentPipeline = GraphicsSettings.currentRenderPipeline;
        
        if (currentPipeline == null)
        {
            Debug.Log("? 使用內建渲染管線（Built-in）");
        }
        else
        {
            Debug.Log($"使用 Scriptable Render Pipeline: {currentPipeline.GetType().Name}");
            Debug.LogWarning("?? 如果使用 URP/HDRP，材質的 Shader 必須相容");
        }
    }
    
    /// <summary>
    /// 檢查專案設定
    /// </summary>
    private void CheckProjectSettings()
    {
        // 檢查 Graphics API
        Debug.Log($"Graphics API: {SystemInfo.graphicsDeviceType}");
        Debug.Log($"Graphics Memory: {SystemInfo.graphicsMemorySize} MB");
        
        // 檢查品質設定
        Debug.Log($"品質等級: {QualitySettings.names[QualitySettings.GetQualityLevel()]}");
        
        // 檢查陰影
        if (QualitySettings.shadows == ShadowQuality.Disable)
        {
            Debug.LogWarning("?? 陰影被停用");
        }
    }
    
    /// <summary>
    /// 取得物件的完整路徑
    /// </summary>
    private string GetFullPath(Transform transform)
    {
        string path = transform.name;
        Transform parent = transform.parent;
        
        while (parent != null)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }
        
        return path;
    }
    
    /// <summary>
    /// 快速修復所有問題
    /// </summary>
    [ContextMenu("快速修復所有渲染問題")]
    public void QuickFixAll()
    {
        autoFix = true;
        DiagnoseScene();
    }
}
