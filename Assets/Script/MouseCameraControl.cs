using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// 滑鼠控制攝影機旋轉
/// 按住滑鼠右鍵可以自由旋轉攝影機視角
/// 支援水平和垂直旋轉，並可設定旋轉範圍
/// </summary>
public class MouseCameraControl : MonoBehaviour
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
    
    [Header("平滑度設定")]
    [Tooltip("攝影機旋轉的平滑度（0=即時，數值越大越平滑）")]
    [SerializeField] private float rotationSmoothing = 5f;
    
    [Header("其他設定")]
    [Tooltip("按住滑鼠右鍵時隱藏游標")]
    [SerializeField] private bool hideCursorWhenRotating = true;
    
    [Tooltip("是否反轉垂直軸（Y軸）")]
    [SerializeField] private bool invertVerticalAxis = false;
    
    [Tooltip("是否反轉水平軸（X軸）")]
    [SerializeField] private bool invertHorizontalAxis = false;
    
    private CinemachineCamera _cinemachineCamera;
    private Transform _cameraTransform;
    private float _currentHorizontalAngle;
    private float _currentVerticalAngle;
    private float _targetHorizontalAngle;
    private float _targetVerticalAngle;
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
        InitializeAngles();
        
        // 儲存原始游標狀態
        _originalCursorLockMode = Cursor.lockState;
        _originalCursorVisible = Cursor.visible;
    }

    private void Update()
    {
        HandleMouseInput();
        UpdateCameraRotation();
    }

    /// <summary>
    /// 設置攝影機組件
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
                _cameraTransform = cam.transform;
                break;
            }
        }

        if (_cinemachineCamera == null)
        {
            Debug.LogWarning("[MouseCameraControl] 找不到追蹤此角色的 Cinemachine Camera！");
            Debug.LogWarning("[MouseCameraControl] 請先使用 CameraViewModes 建立攝影機。");
            enabled = false;
        }
    }

    /// <summary>
    /// 初始化當前角度
    /// </summary>
    private void InitializeAngles()
    {
        if (_cameraTransform != null)
        {
            Vector3 euler = _cameraTransform.eulerAngles;
            _currentHorizontalAngle = _targetHorizontalAngle = euler.y;
            _currentVerticalAngle = _targetVerticalAngle = NormalizeAngle(euler.x);
        }
    }

    /// <summary>
    /// 處理滑鼠輸入
    /// </summary>
    private void HandleMouseInput()
    {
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

            // 更新目標角度
            _targetHorizontalAngle += mouseX * horizontalSensitivity;
            _targetVerticalAngle -= mouseY * verticalSensitivity;

            // 限制垂直角度範圍
            _targetVerticalAngle = Mathf.Clamp(_targetVerticalAngle, minVerticalAngle, maxVerticalAngle);
        }
    }

    /// <summary>
    /// 更新攝影機旋轉
    /// </summary>
    private void UpdateCameraRotation()
    {
        if (_cameraTransform == null) return;

        // 平滑插值到目標角度
        if (rotationSmoothing > 0)
        {
            _currentHorizontalAngle = Mathf.LerpAngle(_currentHorizontalAngle, _targetHorizontalAngle, Time.deltaTime * rotationSmoothing);
            _currentVerticalAngle = Mathf.Lerp(_currentVerticalAngle, _targetVerticalAngle, Time.deltaTime * rotationSmoothing);
        }
        else
        {
            _currentHorizontalAngle = _targetHorizontalAngle;
            _currentVerticalAngle = _targetVerticalAngle;
        }

        // 應用旋轉
        Quaternion targetRotation = Quaternion.Euler(_currentVerticalAngle, _currentHorizontalAngle, 0);
        
        // 計算攝影機位置（繞著角色旋轉）
        Vector3 offset = targetRotation * Vector3.back * GetCameraDistance();
        offset.y += GetCameraHeight();
        
        _cameraTransform.position = transform.position + offset;
        _cameraTransform.LookAt(transform.position + Vector3.up * GetCameraHeight() * 0.5f);
    }

    /// <summary>
    /// 取得攝影機距離
    /// </summary>
    private float GetCameraDistance()
    {
        var cameraViewModes = GetComponent<CameraViewModes>();
        if (cameraViewModes != null)
        {
            // 根據當前視角模式返回適當的距離
            // 這裡使用反射讀取私有欄位，或者你可以在 CameraViewModes 中公開這些值
            var distanceField = typeof(CameraViewModes).GetField("thirdPersonDistance",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (distanceField != null)
            {
                return (float)distanceField.GetValue(cameraViewModes);
            }
        }
        return 6f; // 預設距離
    }

    /// <summary>
    /// 取得攝影機高度
    /// </summary>
    private float GetCameraHeight()
    {
        var cameraViewModes = GetComponent<CameraViewModes>();
        if (cameraViewModes != null)
        {
            var heightField = typeof(CameraViewModes).GetField("thirdPersonHeight",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (heightField != null)
            {
                return (float)heightField.GetValue(cameraViewModes);
            }
        }
        return 3f; // 預設高度
    }

    /// <summary>
    /// 正規化角度到 -180 到 180 範圍
    /// </summary>
    private float NormalizeAngle(float angle)
    {
        while (angle > 180) angle -= 360;
        while (angle < -180) angle += 360;
        return angle;
    }

    /// <summary>
    /// 重置攝影機角度到預設位置
    /// </summary>
    public void ResetCamera()
    {
        _targetHorizontalAngle = 0;
        _targetVerticalAngle = 0;
    }

    /// <summary>
    /// 設定攝影機水平角度
    /// </summary>
    public void SetHorizontalAngle(float angle)
    {
        _targetHorizontalAngle = angle;
    }

    /// <summary>
    /// 設定攝影機垂直角度
    /// </summary>
    public void SetVerticalAngle(float angle)
    {
        _targetVerticalAngle = Mathf.Clamp(angle, minVerticalAngle, maxVerticalAngle);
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

    private void OnDrawGizmosSelected()
    {
        if (_cameraTransform != null)
        {
            // 繪製攝影機視野範圍
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(_cameraTransform.position, 0.5f);
            
            // 繪製視線方向
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(_cameraTransform.position, _cameraTransform.forward * 3f);
        }
    }
}
