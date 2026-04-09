using UnityEngine;

/// <summary>
/// 玩家控制器：處理 WASD 基礎移動、轉向、跳躍與動畫撥放
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    #region 常數配置
    // 預先將字串轉換為 Hash ID，拒絕在 Update 中每幀進行字串比對浪費效能
    private readonly int 常數_動畫_移動速度 = Animator.StringToHash("Speed");
    private readonly int 常數_動畫_跳躍觸發 = Animator.StringToHash("Jump");
    #endregion 常數配置

    #region 基本參數
    [Header("移動設定")]
    [SerializeField] private float moveSpeed = 5f;
    
    [Header("跳躍設定")]
    [Tooltip("跳躍力度")]
    [SerializeField] private float jumpForce = 5f;
    
    [Tooltip("地面檢測距離")]
    [SerializeField] private float groundCheckDistance = 0.2f;
    
    [Tooltip("地面檢測層級（可選，留空則檢測所有）")]
    [SerializeField] private LayerMask groundLayer = -1;
    
    [Header("攝影機相關設定")]
    [Tooltip("移動方向是否相對於攝影機視角")]
    [SerializeField] private bool moveRelativeToCamera = true;
    
    [Tooltip("角色旋轉速度（當跟隨攝影機方向移動時）")]
    [SerializeField] private float rotationSpeed = 10f;
    #endregion 基本參數

    #region 組件參考
    private Rigidbody _rb;
    /// <summary>
    /// 延遲加載 Rigidbody
    /// </summary>
    private Rigidbody Rb => _rb != null ? _rb : (_rb = GetComponent<Rigidbody>());

    private Animator _animator;
    /// <summary>
    /// 延遲加載 Animator。考量到美術模型通常是子物件，使用 GetComponentInChildren 兜底
    /// </summary>
    private Animator Anim => _animator != null ? _animator : (_animator = GetComponentInChildren<Animator>());
    
    private Transform _cameraTransform;
    /// <summary>
    /// 攝影機 Transform（用於計算相對移動方向）
    /// </summary>
    private Transform CameraTransform
    {
        get
        {
            if (_cameraTransform == null)
            {
                _cameraTransform = Camera.main?.transform;
            }
            return _cameraTransform;
        }
    }
    #endregion 組件參考

    #region 生命週期
    private void Start()
    {
        // 初始化時檢查 Rigidbody 設定
        if (Rb == null)
        {
            Debug.LogError("[PlayerController] 缺少 Rigidbody 組件！", this);
            return;
        }
        
        if (Rb.isKinematic)
        {
            Debug.LogWarning("[PlayerController] Rigidbody.IsKinematic 為 true，角色無法移動！請在 Inspector 中取消勾選。", this);
        }
        
        Debug.Log($"[PlayerController] 初始化完成 - MoveSpeed: {moveSpeed}, JumpForce: {jumpForce}", this);
    }
    
    private void Update()
    {
        HandleMovement();
        HandleJump();
    }
    #endregion 生命週期

    #region 核心邏輯
    /// <summary>
    /// 處理平面移動、角色轉向與移動動畫
    /// </summary>
    private void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        
        // 計算移動方向
        Vector3 moveDir;
        
        if (moveRelativeToCamera && CameraTransform != null)
        {
            // 相對於攝影機的移動方向
            moveDir = GetCameraRelativeMovement(h, v);
        }
        else
        {
            // 世界座標的移動方向（原始方式）
            moveDir = new Vector3(h, 0, v).normalized;
        }

        // 1. 處理物理移動
        Rb.linearVelocity = new Vector3(moveDir.x * moveSpeed, Rb.linearVelocity.y, moveDir.z * moveSpeed);

        // 2. 處理角色轉向
        if (moveDir != Vector3.zero)
        {
            // 平滑旋轉角色朝向移動方向
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // 3. 處理動畫：傳入移動向量的長度 (0 為 Idle，大於 0 則進入 Run)
        if (Anim != null)
        {
            Anim.SetFloat(常數_動畫_移動速度, moveDir.magnitude);
        }
    }

    /// <summary>
    /// 計算相對於攝影機的移動方向
    /// </summary>
    /// <param name="horizontal">水平輸入 (-1 到 1)</param>
    /// <param name="vertical">垂直輸入 (-1 到 1)</param>
    /// <returns>世界座標中的移動方向向量</returns>
    private Vector3 GetCameraRelativeMovement(float horizontal, float vertical)
    {
        // 獲取攝影機的前方和右方向（只取 XZ 平面，忽略 Y 軸）
        Vector3 cameraForward = CameraTransform.forward;
        Vector3 cameraRight = CameraTransform.right;
        
        // 將方向投影到水平面（移除 Y 分量）
        cameraForward.y = 0;
        cameraRight.y = 0;
        
        // 正規化向量
        cameraForward.Normalize();
        cameraRight.Normalize();
        
        // 根據輸入計算移動方向
        Vector3 moveDirection = (cameraForward * vertical + cameraRight * horizontal).normalized;
        
        return moveDirection;
    }

    /// <summary>
    /// 處理跳躍與跳躍動畫
    /// </summary>
    private void HandleJump()
    {
        // 當按下空白鍵且在地面上時，執行跳躍
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            Rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            if (Anim != null)
            {
                Anim.SetTrigger(常數_動畫_跳躍觸發);
            }
            
            Debug.Log("[PlayerController] 跳躍！", this);
        }
    }
    
    /// <summary>
    /// 檢查角色是否在地面上
    /// 使用兩種方法：速度檢測 + 射線檢測，確保更準確
    /// </summary>
    /// <returns>是否在地面上</returns>
    private bool IsGrounded()
    {
        // 方法 1：檢查垂直速度（快速但不太準確）
        bool velocityCheck = Mathf.Abs(Rb.linearVelocity.y) < 0.01f;
        
        // 方法 2：射線檢測（準確但稍微耗效能）
        bool raycastCheck = Physics.Raycast(
            transform.position, 
            Vector3.down, 
            groundCheckDistance,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );
        
        // 兩種方法都通過才算在地面上
        return velocityCheck || raycastCheck;
    }
    #endregion 核心邏輯
    
    #region 除錯繪製
    /// <summary>
    /// 在 Scene 視圖中繪製地面檢測射線（幫助調整參數）
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        // 繪製地面檢測射線
        Gizmos.color = IsGrounded() ? Color.green : Color.red;
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + Vector3.down * groundCheckDistance;
        Gizmos.DrawLine(startPos, endPos);
        Gizmos.DrawWireSphere(endPos, 0.1f);
    }
    #endregion 除錯繪製
}