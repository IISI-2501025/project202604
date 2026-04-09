using UnityEngine;

/// <summary>
/// 收集道具管理器
/// 管理所有收集到的道具，記錄分數和數量
/// </summary>
public class CollectibleManager : MonoBehaviour
{
    [Header("統計資訊")]
    [SerializeField] private int totalScore = 0;
    [SerializeField] private int itemsCollected = 0;
    
    [Header("顯示設定")]
    [SerializeField] private bool showOnScreen = true;
    [SerializeField] private bool showDebugMessages = true;
    
    private static CollectibleManager _instance;
    public static CollectibleManager Instance => _instance;
    
    private void Awake()
    {
        // 單例模式
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = this;
        DontDestroyOnLoad(gameObject);
        
        Debug.Log("? [CollectibleManager] 收集管理器已啟動", this);
    }
    
    /// <summary>
    /// 當道具被收集時呼叫
    /// </summary>
    public void OnItemCollected(Collectible item, int points)
    {
        itemsCollected++;
        totalScore += points;
        
        if (showDebugMessages)
        {
            Debug.Log($"?? [CollectibleManager] 收集道具！總數: {itemsCollected}, 總分: {totalScore}", this);
        }
    }
    
    /// <summary>
    /// 取得當前總分
    /// </summary>
    public int GetTotalScore()
    {
        return totalScore;
    }
    
    /// <summary>
    /// 取得收集的道具數量
    /// </summary>
    public int GetItemsCollected()
    {
        return itemsCollected;
    }
    
    /// <summary>
    /// 重置統計
    /// </summary>
    public void ResetStats()
    {
        totalScore = 0;
        itemsCollected = 0;
        
        if (showDebugMessages)
        {
            Debug.Log("[CollectibleManager] 統計已重置", this);
        }
    }
    
    /// <summary>
    /// 在畫面上顯示統計資訊
    /// </summary>
    private void OnGUI()
    {
        if (!showOnScreen) return;
        
        // 背景框
        GUI.Box(new Rect(10, 470, 250, 80), "收集統計");
        
        // 顯示資訊
        GUI.Label(new Rect(20, 495, 230, 25), $"收集數量: {itemsCollected}");
        GUI.Label(new Rect(20, 520, 230, 25), $"總分: {totalScore}");
    }
}
