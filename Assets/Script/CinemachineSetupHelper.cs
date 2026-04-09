using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// Cinemachine 設置輔助工具：自動設置攝影機追蹤角色
/// 使用方法：
/// 1. 將此腳本掛載到你的角色物件上
/// 2. 進入 Play 模式，腳本會自動建立 Cinemachine 攝影機
/// 或者在 Editor 中點擊 GameObject > Cinemachine > Create Follow Camera
/// </summary>
public class CinemachineSetupHelper : MonoBehaviour
{
    [Header("攝影機設定")]
    [Tooltip("攝影機距離角色的偏移（X=左右, Y=高度, Z=前後距離）")]
    [SerializeField] private Vector3 followOffset = new Vector3(0, 3, -6);
    
    [Tooltip("攝影機跟隨的平滑度（數值越大越平滑但越遲鈍）")]
    [SerializeField] private float followDamping = 1f;
    
    [Tooltip("攝影機旋轉的平滑度")]
    [SerializeField] private float rotationDamping = 1f;
    
    [Header("自動設置")]
    [Tooltip("勾選後在 Play 時自動建立 Cinemachine 攝影機")]
    [SerializeField] private bool autoSetupOnPlay = true;
    
    private CinemachineCamera _cinemachineCamera;

    private void Start()
    {
        if (autoSetupOnPlay)
        {
            SetupCinemachineCamera();
        }
    }

    /// <summary>
    /// 自動設置 Cinemachine 攝影機
    /// </summary>
    public void SetupCinemachineCamera()
    {
        // 檢查是否已經有 CinemachineCamera 追蹤此物件
        var existingCameras = FindObjectsByType<CinemachineCamera>(FindObjectsSortMode.None);
        foreach (var cam in existingCameras)
        {
            if (cam.Follow == transform)
            {
                Debug.Log($"[CinemachineSetup] 已經有 CinemachineCamera '{cam.name}' 在追蹤角色", cam);
                _cinemachineCamera = cam;
                return;
            }
        }

        // 檢查主攝影機是否有 CinemachineBrain
        var mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("[CinemachineSetup] 場景中找不到 Main Camera！");
            return;
        }

        var brain = mainCamera.GetComponent<CinemachineBrain>();
        if (brain == null)
        {
            Debug.Log("[CinemachineSetup] 主攝影機沒有 CinemachineBrain，正在自動新增...");
            brain = mainCamera.gameObject.AddComponent<CinemachineBrain>();
        }

        // 建立新的 Cinemachine Camera
        GameObject vcamObject = new GameObject("CM Follow Camera");
        _cinemachineCamera = vcamObject.AddComponent<CinemachineCamera>();

        // 設定追蹤目標
        _cinemachineCamera.Follow = transform;
        _cinemachineCamera.LookAt = transform;

        // 設定優先級
        _cinemachineCamera.Priority.Value = 10;

        // 新增 CinemachineFollow 組件來處理位置跟隨
        var followComponent = vcamObject.AddComponent<CinemachineFollow>();
        followComponent.FollowOffset = followOffset;
        followComponent.TrackerSettings.PositionDamping = new Vector3(followDamping, followDamping, followDamping);

        // 新增 CinemachineRotationComposer 組件來處理旋轉和構圖
        var rotationComposer = vcamObject.AddComponent<CinemachineRotationComposer>();
        rotationComposer.Damping = new Vector3(rotationDamping, rotationDamping, 0);

        Debug.Log($"[CinemachineSetup] ? 成功建立 Cinemachine 攝影機！\n" +
                  $"追蹤目標: {transform.name}\n" +
                  $"偏移: {followOffset}\n" +
                  $"跟隨平滑度: {followDamping}", vcamObject);
    }

    // 在 Scene 視圖中繪製攝影機位置的輔助線
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 cameraPosition = transform.position + transform.TransformDirection(followOffset);
        
        // 繪製攝影機位置
        Gizmos.DrawWireSphere(cameraPosition, 0.3f);
        
        // 繪製連線
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, cameraPosition);
        
        // 繪製視線方向
        Gizmos.color = Color.red;
        Vector3 lookDirection = (transform.position - cameraPosition).normalized;
        Gizmos.DrawRay(cameraPosition, lookDirection * 2f);
    }
}
