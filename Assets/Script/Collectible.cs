using UnityEngine;

/// <summary>
/// 收集道具腳本
/// 當玩家觸碰到此物件時，會自動消失並觸發收集效果
/// </summary>
public class Collectible : MonoBehaviour
{
    [Header("收集設定")]
    [Tooltip("收集時播放的音效")]
    [SerializeField] private AudioClip collectSound;
    
    [Tooltip("收集時的特效（可選）")]
    [SerializeField] private GameObject collectEffect;
    
    [Tooltip("道具分數")]
    [SerializeField] private int points = 10;
    
    [Tooltip("收集時是否旋轉")]
    [SerializeField] private bool rotateWhileIdle = true;
    
    [Tooltip("旋轉速度")]
    [SerializeField] private float rotationSpeed = 50f;
    
    [Tooltip("收集後延遲消失時間（秒）")]
    [SerializeField] private float destroyDelay = 0f;
    
    [Header("調試資訊")]
    [SerializeField] private bool showDebugMessages = true;
    
    private void Start()
    {
        // 確保有 Collider 且設為 Trigger
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            Debug.LogWarning($"[Collectible] {gameObject.name} 沒有 Collider！正在自動添加...", this);
            col = gameObject.AddComponent<SphereCollider>();
        }
        
        if (!col.isTrigger)
        {
            Debug.LogWarning($"[Collectible] {gameObject.name} 的 Collider 不是 Trigger！已自動設定為 Trigger", this);
            col.isTrigger = true;
        }
        
        if (showDebugMessages)
        {
            Debug.Log($"? [Collectible] {gameObject.name} 已準備就緒 - 分數: {points}", this);
        }
    }
    
    private void Update()
    {
        // 讓道具旋轉（視覺效果）
        if (rotateWhileIdle)
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }
    
    /// <summary>
    /// 當玩家觸碰到道具時觸發
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        // 檢查是否是玩家
        if (other.CompareTag("Player"))
        {
            Collect(other.gameObject);
        }
        else if (showDebugMessages)
        {
            // 調試訊息：不是玩家觸碰
            Debug.Log($"[Collectible] {other.name} 觸碰到道具，但不是玩家（Tag: {other.tag}）", this);
        }
    }
    
    /// <summary>
    /// 執行收集邏輯
    /// </summary>
    private void Collect(GameObject player)
    {
        if (showDebugMessages)
        {
            Debug.Log($"?? [Collectible] {player.name} 收集了 {gameObject.name}！獲得 {points} 分！", this);
        }
        
        // 播放收集音效
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }
        
        // 生成收集特效
        if (collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }
        
        // 通知收集管理器（如果有的話）
        CollectibleManager manager = FindObjectOfType<CollectibleManager>();
        if (manager != null)
        {
            manager.OnItemCollected(this, points);
        }
        else if (showDebugMessages)
        {
            Debug.LogWarning("[Collectible] 沒有找到 CollectibleManager，分數不會被記錄", this);
        }
        
        // 銷毀道具
        Destroy(gameObject, destroyDelay);
    }
    
    /// <summary>
    /// 在 Scene 視圖中繪製收集範圍（幫助調試）
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            Gizmos.color = Color.yellow;
            
            if (col is SphereCollider)
            {
                SphereCollider sphere = (SphereCollider)col;
                Gizmos.DrawWireSphere(transform.position, sphere.radius * transform.localScale.x);
            }
            else if (col is BoxCollider)
            {
                BoxCollider box = (BoxCollider)col;
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawWireCube(box.center, box.size);
            }
        }
    }
}
