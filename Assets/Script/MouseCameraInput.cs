using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// Cinemachine 輸入提供者 - 滑鼠控制
/// 為 Cinemachine 提供滑鼠輸入，實現右鍵拖動旋轉攝影機
/// 使用 CinemachineInputAxisController 來控制攝影機
/// </summary>
[RequireComponent(typeof(CameraViewModes))]
public class MouseCameraInput : MonoBehaviour
{
    [Header("滑鼠控制設定")]
    [Tooltip("用於旋轉攝影機的滑鼠按鍵")]
    [SerializeField] private MouseButton rotateButton = MouseButton.Right;
    
    [Tooltip("滑鼠水平移動的靈敏度")]
    [SerializeField] private float horizontalSensitivity = 3f;
    
    [Tooltip("滑鼠垂直移動的靈敏度")]
    [SerializeField] private float verticalSensitivity = 3f;
    
    [Header("旋轉範圍限制")]
    [Tooltip("垂直旋轉的最小角度（向下看）")]
    [SerializeField] private float minVerticalAngle = -30f;
    
    [Tooltip("垂直旋轉的最大角度（向上看）")]
    [SerializeField] private float maxVerticalAngle = 60f;
    
    [Header("其他設定")]
    [Tooltip("按住滑鼠右鍵時隱藏游標")]
    [SerializeField] private bool hideCursorWhenRotating = true;
    
    [Tooltip("是否反轉垂直軸（Y軸）")]
    [SerializeField] private bool invertVerticalAxis = false;
    
    [Tooltip("是否反轉水平軸（X軸）")]
    [SerializeField] private bool invertHorizontalAxis = false;
    
    [Tooltip("啟用滑鼠控制")]
    [SerializeField] private bool enableMouseControl = true;

    private CinemachineCamera _cinemachineCamera;
    private CinemachineOrbitalFollow _orbitalFollow;
    private bool _isRotating;
    private CursorLockMode _originalCursorLockMode;
    private bool _originalCursorVisible;

    /// <summary>
    /// 滑鼠按鍵列舉
    /// </summary>
    public enum MouseButton
    {
        Left = 0,
        Right = 1,
        Middle = 2
    }

    private void Start()
    {
        SetupCamera();
        
        // 儲存原始游標狀態
        _originalCursorLockMode = Cursor.lockState;
        _originalCursorVisible = Cursor.visible;
    }

    private void Update()
    {
        if (!enableMouseControl) return;
        
        HandleMouseInput();
    }

    /// <summary>
    /// 設置攝影機組件，嘗試加入 Orbital Follow 以支援滑鼠控制
    /// </summary>
    private void SetupCamera()
    {
        // 尋找追蹤此角色的 Cinemachine Camera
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
            Debug.LogWarning("[MouseCameraInput] 找不到追蹤此角色的 Cinemachine Camera！");
            Debug.LogWarning("[MouseCameraInput] 請先使用 CameraViewModes 建立攝影機。");
            enabled = false;
            return;
        }

        // 嘗試取得或新增 CinemachineOrbitalFollow
        _orbitalFollow = _cinemachineCamera.GetComponent<CinemachineOrbitalFollow>();
        if (_orbitalFollow == null)
        {
            Debug.Log("[MouseCameraInput] 正在設置 Orbital Follow 以支援滑鼠控制...");
            ConvertToOrbitalFollow();
        }

        // 設定 Orbital Follow 的範圍
        if (_orbitalFollow != null)
        {
            _orbitalFollow.VerticalAxis.Range = new Vector2(minVerticalAngle, maxVerticalAngle);
        }
    }

    /// <summary>
    /// 轉換為 Orbital Follow 模式
    /// </summary>
    private void ConvertToOrbitalFollow()
    {
        // 移除舊的 Follow 組件
        var oldFollow = _cinemachineCamera.GetComponent<CinemachineFollow>();
        Vector3 offset = Vector3.zero;
        
        if (oldFollow != null)
        {
            offset = oldFollow.FollowOffset;
            Destroy(oldFollow);
        }

        // 新增 Orbital Follow
        _orbitalFollow = _cinemachineCamera.gameObject.AddComponent<CinemachineOrbitalFollow>();
        
        // 設定參數
        float distance = offset.z != 0 ? Mathf.Abs(offset.z) : 6f;
        float height = offset.y;
        
        _orbitalFollow.TrackerSettings.PositionDamping = Vector3.one;
        _orbitalFollow.OrbitStyle = CinemachineOrbitalFollow.OrbitStyles.ThreeRing;
        _orbitalFollow.Radius = distance;
        
        // 設定水平軸
        _orbitalFollow.HorizontalAxis.Range = new Vector2(-180, 180);
        _orbitalFollow.HorizontalAxis.Wrap = true;
        _orbitalFollow.HorizontalAxis.Value = 0;
        
        // 設定垂直軸
        _orbitalFollow.VerticalAxis.Range = new Vector2(minVerticalAngle, maxVerticalAngle);
        _orbitalFollow.VerticalAxis.Value = height;
        
        // 設定徑向軸（距離）
        _orbitalFollow.RadialAxis.Range = new Vector2(distance * 0.5f, distance * 1.5f);
        _orbitalFollow.RadialAxis.Value = distance;

        Debug.Log($"[MouseCameraInput] 已轉換為 Orbital Follow 模式 (距離: {distance}, 高度: {height})");
    }

    /// <summary>
    /// 處理滑鼠輸入
    /// </summary>
    private void HandleMouseInput()
    {
        if (_orbitalFollow == null) return;

        // 檢查滑鼠按鍵狀態
        bool isButtonPressed = Input.GetMouseButton((int)rotateButton);
        bool isButtonDown = Input.GetMouseButtonDown((int)rotateButton);
        bool isButtonUp = Input.GetMouseButtonUp((int)rotateButton);

        // 按下滑鼠按鍵
        if (isButtonDown)
        {
            _isRotating = true;
            
            if (hideCursorWhenRotating)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        // 放開滑鼠按鍵
        if (isButtonUp)
        {
            _isRotating = false;
            
            if (hideCursorWhenRotating)
            {
                Cursor.lockState = _originalCursorLockMode;
                Cursor.visible = _originalCursorVisible;
            }
        }

        // 當按住滑鼠按鍵時，讀取滑鼠移動
        if (isButtonPressed && _isRotating)
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            // 應用反轉設定
            if (invertHorizontalAxis) mouseX = -mouseX;
            if (invertVerticalAxis) mouseY = -mouseY;

            // 更新 Orbital Follow 的軸值
            _orbitalFollow.HorizontalAxis.Value += mouseX * horizontalSensitivity;
            _orbitalFollow.VerticalAxis.Value -= mouseY * verticalSensitivity;

            // 確保垂直軸在範圍內
            _orbitalFollow.VerticalAxis.Value = Mathf.Clamp(
                _orbitalFollow.VerticalAxis.Value, 
                minVerticalAngle, 
                maxVerticalAngle);
        }
    }

    /// <summary>
    /// 重置攝影機角度到預設位置
    /// </summary>
    public void ResetCamera()
    {
        if (_orbitalFollow != null)
        {
            _orbitalFollow.HorizontalAxis.Value = 0;
            _orbitalFollow.VerticalAxis.Value = 0;
        }
    }

    /// <summary>
    /// 設定攝影機水平角度
    /// </summary>
    public void SetHorizontalAngle(float angle)
    {
        if (_orbitalFollow != null)
        {
            _orbitalFollow.HorizontalAxis.Value = angle;
        }
    }

    /// <summary>
    /// 設定攝影機垂直角度
    /// </summary>
    public void SetVerticalAngle(float angle)
    {
        if (_orbitalFollow != null)
        {
            _orbitalFollow.VerticalAxis.Value = Mathf.Clamp(angle, minVerticalAngle, maxVerticalAngle);
        }
    }

    /// <summary>
    /// 啟用或停用滑鼠控制
    /// </summary>
    public void SetMouseControlEnabled(bool enabled)
    {
        enableMouseControl = enabled;
        
        if (!enabled && _isRotating && hideCursorWhenRotating)
        {
            Cursor.lockState = _originalCursorLockMode;
            Cursor.visible = _originalCursorVisible;
            _isRotating = false;
        }
    }

    private void OnDisable()
    {
        // 停用時恢復游標狀態
        if (_isRotating && hideCursorWhenRotating)
        {
            Cursor.lockState = _originalCursorLockMode;
            Cursor.visible = _originalCursorVisible;
            _isRotating = false;
        }
    }

    private void OnValidate()
    {
        // 當參數改變時，更新 Orbital Follow 的範圍
        if (_orbitalFollow != null && Application.isPlaying)
        {
            _orbitalFollow.VerticalAxis.Range = new Vector2(minVerticalAngle, maxVerticalAngle);
        }
    }
}
