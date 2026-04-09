using UnityEngine;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;

/// <summary>
/// 攝影機視角模式管理器
/// 提供多種視角追蹤模式，並可在運行時切換
/// </summary>
public class CameraViewModes : MonoBehaviour
{
    [Header("視角模式選擇")]
    [Tooltip("選擇攝影機追蹤模式")]
    [SerializeField] private ViewMode viewMode = ViewMode.ThirdPersonFollow;
    
    [Header("第三人稱視角設定")]
    [Tooltip("攝影機在角色後方的距離")]
    [SerializeField] private float thirdPersonDistance = 6f;
    
    [Tooltip("攝影機的高度")]
    [SerializeField] private float thirdPersonHeight = 3f;
    
    [Tooltip("攝影機是否跟隨角色旋轉")]
    [SerializeField] private bool followCharacterRotation = true;
    
    [Header("第一人稱視角設定")]
    [Tooltip("第一人稱攝影機的高度偏移（頭部位置）")]
    [SerializeField] private float firstPersonHeadHeight = 1.6f;
    
    [Header("俯視視角設定")]
    [Tooltip("俯視視角的高度")]
    [SerializeField] private float topDownHeight = 12f;
    
    [Tooltip("俯視視角的後方距離")]
    [SerializeField] private float topDownDistance = 8f;
    
    [Header("平滑度設定")]
    [Tooltip("位置跟隨平滑度")]
    [SerializeField] private float positionDamping = 1f;
    
    [Tooltip("旋轉跟隨平滑度")]
    [SerializeField] private float rotationDamping = 1f;
    
    [Header("按鍵切換 (可選)")]
    [Tooltip("按下此鍵切換視角（留空則不使用）")]
    [SerializeField] private KeyCode switchViewKey = KeyCode.V;
    
    [Tooltip("啟用按鍵切換視角")]
    [SerializeField] private bool enableKeySwitching = false;
    
    private CinemachineCamera _cinemachineCamera;
    private CinemachineFollow _followComponent;
    private CinemachineRotationComposer _rotationComposer;
    private ViewMode _currentViewMode;

    /// <summary>
    /// 視角模式列舉
    /// </summary>
    public enum ViewMode
    {
        ThirdPersonFollow,      // 第三人稱跟隨（攝影機跟著角色旋轉）
        ThirdPersonFixed,       // 第三人稱固定（攝影機不跟著角色旋轉）
        FirstPerson,            // 第一人稱
        TopDown,                // 俯視視角
        ThirdPersonShoulder     // 第三人稱肩後視角（略微偏移）
    }

    private void Start()
    {
        SetupCamera();
        ApplyViewMode(viewMode);
    }

    private void Update()
    {
        // 按鍵切換視角
        if (enableKeySwitching && Input.GetKeyDown(switchViewKey))
        {
            SwitchToNextViewMode();
        }
    }

    /// <summary>
    /// 設置攝影機組件
    /// </summary>
    private void SetupCamera()
    {
        // 尋找或建立 Cinemachine Camera
        var existingCameras = FindObjectsByType<CinemachineCamera>(FindObjectsSortMode.None);
        foreach (var cam in existingCameras)
        {
            if (cam.Follow == transform)
            {
                _cinemachineCamera = cam;
                break;
            }
        }

        if (_cinemachineCamera == null)
        {
            Debug.LogWarning("[CameraViewModes] 找不到追蹤此角色的 Cinemachine Camera，正在建立新的...");
            CreateNewCamera();
        }

        // 取得組件參考
        _followComponent = _cinemachineCamera.GetComponent<CinemachineFollow>();
        _rotationComposer = _cinemachineCamera.GetComponent<CinemachineRotationComposer>();

        // 如果沒有這些組件，新增它們
        if (_followComponent == null)
        {
            _followComponent = _cinemachineCamera.gameObject.AddComponent<CinemachineFollow>();
        }
        if (_rotationComposer == null)
        {
            _rotationComposer = _cinemachineCamera.gameObject.AddComponent<CinemachineRotationComposer>();
        }
    }

    /// <summary>
    /// 建立新的攝影機
    /// </summary>
    private void CreateNewCamera()
    {
        var mainCamera = Camera.main;
        if (mainCamera != null)
        {
            var brain = mainCamera.GetComponent<CinemachineBrain>();
            if (brain == null)
            {
                mainCamera.gameObject.AddComponent<CinemachineBrain>();
            }
        }

        GameObject vcamObject = new GameObject("CM ViewMode Camera");
        _cinemachineCamera = vcamObject.AddComponent<CinemachineCamera>();
        _cinemachineCamera.Follow = transform;
        _cinemachineCamera.LookAt = transform;
        _cinemachineCamera.Priority.Value = 10;
    }

    /// <summary>
    /// 應用指定的視角模式
    /// </summary>
    public void ApplyViewMode(ViewMode mode)
    {
        if (_followComponent == null || _rotationComposer == null)
        {
            Debug.LogError("[CameraViewModes] 攝影機組件未初始化！");
            return;
        }

        _currentViewMode = mode;
        viewMode = mode;

        switch (mode)
        {
            case ViewMode.ThirdPersonFollow:
                SetThirdPersonFollow();
                break;

            case ViewMode.ThirdPersonFixed:
                SetThirdPersonFixed();
                break;

            case ViewMode.FirstPerson:
                SetFirstPerson();
                break;

            case ViewMode.TopDown:
                SetTopDown();
                break;

            case ViewMode.ThirdPersonShoulder:
                SetThirdPersonShoulder();
                break;
        }

        Debug.Log($"[CameraViewModes] 已切換到視角模式: {mode}");
    }

    /// <summary>
    /// 第三人稱跟隨模式（攝影機會跟著角色旋轉）
    /// </summary>
    private void SetThirdPersonFollow()
    {
        _followComponent.FollowOffset = new Vector3(0, thirdPersonHeight, -thirdPersonDistance);
        _followComponent.TrackerSettings.BindingMode = BindingMode.LockToTargetWithWorldUp;
        _followComponent.TrackerSettings.PositionDamping = new Vector3(positionDamping, positionDamping, positionDamping);
        
        _rotationComposer.Damping = new Vector3(rotationDamping, rotationDamping, 0);
        
        // 讓攝影機跟隨角色旋轉
        var rotateWithTarget = _cinemachineCamera.GetComponent<CinemachineRotateWithFollowTarget>();
        if (rotateWithTarget == null && followCharacterRotation)
        {
            rotateWithTarget = _cinemachineCamera.gameObject.AddComponent<CinemachineRotateWithFollowTarget>();
        }
        else if (rotateWithTarget != null)
        {
            rotateWithTarget.enabled = followCharacterRotation;
        }
    }

    /// <summary>
    /// 第三人稱固定模式（攝影機不跟著角色旋轉，只看向角色）
    /// </summary>
    private void SetThirdPersonFixed()
    {
        _followComponent.FollowOffset = new Vector3(0, thirdPersonHeight, -thirdPersonDistance);
        _followComponent.TrackerSettings.BindingMode = BindingMode.WorldSpace;
        _followComponent.TrackerSettings.PositionDamping = new Vector3(positionDamping, positionDamping, positionDamping);
        
        _rotationComposer.Damping = new Vector3(rotationDamping, rotationDamping, 0);
        
        // 停用旋轉跟隨
        var rotateWithTarget = _cinemachineCamera.GetComponent<CinemachineRotateWithFollowTarget>();
        if (rotateWithTarget != null)
        {
            rotateWithTarget.enabled = false;
        }
    }

    /// <summary>
    /// 第一人稱視角
    /// </summary>
    private void SetFirstPerson()
    {
        _followComponent.FollowOffset = new Vector3(0, firstPersonHeadHeight, 0);
        _followComponent.TrackerSettings.BindingMode = BindingMode.LockToTargetWithWorldUp;
        _followComponent.TrackerSettings.PositionDamping = new Vector3(0.1f, 0.1f, 0.1f);
        
        _rotationComposer.Damping = new Vector3(0.1f, 0.1f, 0);
        
        // 啟用旋轉跟隨
        var rotateWithTarget = _cinemachineCamera.GetComponent<CinemachineRotateWithFollowTarget>();
        if (rotateWithTarget == null)
        {
            rotateWithTarget = _cinemachineCamera.gameObject.AddComponent<CinemachineRotateWithFollowTarget>();
        }
        rotateWithTarget.enabled = true;
        rotateWithTarget.Damping = 0.1f;
    }

    /// <summary>
    /// 俯視視角（類似 RTS/MOBA 遊戲）
    /// </summary>
    private void SetTopDown()
    {
        _followComponent.FollowOffset = new Vector3(0, topDownHeight, -topDownDistance);
        _followComponent.TrackerSettings.BindingMode = BindingMode.WorldSpace;
        _followComponent.TrackerSettings.PositionDamping = new Vector3(positionDamping * 0.5f, positionDamping * 0.5f, positionDamping * 0.5f);
        
        _rotationComposer.Damping = Vector3.zero;
        
        // 停用旋轉跟隨
        var rotateWithTarget = _cinemachineCamera.GetComponent<CinemachineRotateWithFollowTarget>();
        if (rotateWithTarget != null)
        {
            rotateWithTarget.enabled = false;
        }
    }

    /// <summary>
    /// 第三人稱肩後視角（略微偏移到右側）
    /// </summary>
    private void SetThirdPersonShoulder()
    {
        _followComponent.FollowOffset = new Vector3(1.5f, thirdPersonHeight - 0.5f, -thirdPersonDistance + 1f);
        _followComponent.TrackerSettings.BindingMode = BindingMode.LockToTargetWithWorldUp;
        _followComponent.TrackerSettings.PositionDamping = new Vector3(positionDamping, positionDamping, positionDamping);
        
        _rotationComposer.Damping = new Vector3(rotationDamping * 0.7f, rotationDamping * 0.7f, 0);
        
        // 啟用旋轉跟隨
        var rotateWithTarget = _cinemachineCamera.GetComponent<CinemachineRotateWithFollowTarget>();
        if (rotateWithTarget == null)
        {
            rotateWithTarget = _cinemachineCamera.gameObject.AddComponent<CinemachineRotateWithFollowTarget>();
        }
        rotateWithTarget.enabled = true;
        rotateWithTarget.Damping = rotationDamping * 0.5f;
    }

    /// <summary>
    /// 切換到下一個視角模式
    /// </summary>
    public void SwitchToNextViewMode()
    {
        int currentIndex = (int)_currentViewMode;
        int nextIndex = (currentIndex + 1) % System.Enum.GetValues(typeof(ViewMode)).Length;
        ApplyViewMode((ViewMode)nextIndex);
    }

    /// <summary>
    /// 在編輯器中繪製攝影機位置預覽
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        Vector3 cameraPosition;
        
        switch (viewMode)
        {
            case ViewMode.ThirdPersonFollow:
            case ViewMode.ThirdPersonFixed:
                cameraPosition = transform.position + new Vector3(0, thirdPersonHeight, -thirdPersonDistance);
                break;
            
            case ViewMode.FirstPerson:
                cameraPosition = transform.position + new Vector3(0, firstPersonHeadHeight, 0);
                break;
            
            case ViewMode.TopDown:
                cameraPosition = transform.position + new Vector3(0, topDownHeight, -topDownDistance);
                break;
            
            case ViewMode.ThirdPersonShoulder:
                cameraPosition = transform.position + new Vector3(1.5f, thirdPersonHeight - 0.5f, -thirdPersonDistance + 1f);
                break;
            
            default:
                cameraPosition = transform.position;
                break;
        }
        
        // 繪製攝影機位置
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(cameraPosition, 0.3f);
        
        // 繪製連線
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, cameraPosition);
        
        // 繪製視線方向
        Gizmos.color = Color.red;
        Vector3 lookDirection = (transform.position - cameraPosition).normalized;
        Gizmos.DrawRay(cameraPosition, lookDirection * 2f);
        
        // 顯示模式名稱
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(cameraPosition + Vector3.up * 0.5f, $"視角: {viewMode}");
        #endif
    }
}
