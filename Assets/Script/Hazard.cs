using UnityEngine;
using System.Threading.Tasks;

/// <summary>
/// 障礙物邏輯：碰到時重置玩家位置
/// </summary>
public class Hazard : MonoBehaviour
{
    #region 常數配置
    private const string 常數_玩家標籤 = "Player";
    #endregion 常數配置

    #region 基本參數
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private int respawnDelayMs = 500;
    #endregion 基本參數

    #region 核心邏輯
    /// <summary>
    /// 觸發偵測
    /// </summary>
    private async void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(常數_玩家標籤))
        {
            await HandlePlayerRespawnAsync(other.gameObject);
        }
    }

    /// <summary>
    /// 處理玩家重生流程 (非同步執行，不阻擋主執行緒)
    /// </summary>
    private async Task HandlePlayerRespawnAsync(GameObject player)
    {
        var rb = player.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // 完美取代 yield return new WaitForSeconds()
        await Task.Delay(respawnDelayMs);

        // 確保等待期間物件沒被意外銷毀
        if (player == null) return;

        player.transform.position = respawnPoint != null ? respawnPoint.position : Vector3.zero;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
        }
    }
    #endregion 核心邏輯
}