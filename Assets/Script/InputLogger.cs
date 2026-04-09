using UnityEngine;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// «צֱה÷Êֵ¥°O¿‎¾¹
/// °O¿‎©ׂ¦³«צֱה¿י₪J¡Aְ°§U¶Eֲ_±±¨מ°ÝֳD
/// </summary>
public class InputLogger : MonoBehaviour
{
    [Header("°O¿‎³]©w")]
    [Tooltip("±ׂ¥־«צֱה°O¿‎")]
    [SerializeField] private bool enableLogging = true;
    
    [Tooltip("¦bµe­±₪Wֵד¥Ü«צֱה°O¿‎")]
    [SerializeField] private bool showOnScreen = true;
    
    [Tooltip("°O¿‎²¾°Ê¿י₪J¡]WASD/₪ט¦Vֱה¡^")]
    [SerializeField] private bool logMovement = true;
    
    [Tooltip("°O¿‎¸ץֵD¿י₪J¡]×ֵ¥ױֱה¡^")]
    [SerializeField] private bool logJump = true;
    
    [Tooltip("°O¿‎·ֶ¹«¿י₪J")]
    [SerializeField] private bool logMouse = true;
    
    [Tooltip("³ּ¦h«O¯d´Xµ§°O¿‎")]
    [SerializeField] private int maxLogEntries = 20;
    
    [Header("²־­p¸ך°T")]
    [SerializeField] private int totalWPressed = 0;
    [SerializeField] private int totalAPressed = 0;
    [SerializeField] private int totalSPressed = 0;
    [SerializeField] private int totalDPressed = 0;
    [SerializeField] private int totalSpacePressed = 0;
    [SerializeField] private int totalMouseRightPressed = 0;
    
    private Queue<string> _logEntries = new Queue<string>();
    private float _startTime;
    private StringBuilder _displayText = new StringBuilder();
    
    // °O¿‎«צֱה×¬÷A
    private bool _wPressed = false;
    private bool _aPressed = false;
    private bool _sPressed = false;
    private bool _dPressed = false;
    private bool _spacePressed = false;
    private bool _mouseRightPressed = false;
    
    private void Start()
    {
        _startTime = Time.time;
        
        Debug.Log("שששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששש");
        Debug.Log("?? «צֱה÷Êֵ¥°O¿‎¾¹₪w±ׂ°Ê");
        Debug.Log("שששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששש");
        Debug.Log("÷Êֵ¥¶µ¥״¡G");
        if (logMovement) Debug.Log("  ? WASD ²¾°Êֱה");
        if (logJump) Debug.Log("  ? ×ֵ¥ױֱה¡]¸ץֵD¡^");
        if (logMouse) Debug.Log("  ? ·ֶ¹««צֱה");
        Debug.Log("שששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששש\n");
    }
    
    private void Update()
    {
        if (!enableLogging) return;
        
        float currentTime = Time.time - _startTime;
        
        // °O¿‎²¾°Ê¿י₪J
        if (logMovement)
        {
            CheckKey(KeyCode.W, ref _wPressed, ref totalWPressed, "W", currentTime);
            CheckKey(KeyCode.A, ref _aPressed, ref totalAPressed, "A", currentTime);
            CheckKey(KeyCode.S, ref _sPressed, ref totalSPressed, "S", currentTime);
            CheckKey(KeyCode.D, ref _dPressed, ref totalDPressed, "D", currentTime);
            
            // °O¿‎²¾°Ê¶b¿י₪J­ָ
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            
            if (h != 0 || v != 0)
            {
                if (Time.frameCount % 60 == 0) // ¨C60´V°O¿‎₪@¦¸¡Aֱ׳§K₪׃¦h°O¿‎
                {
                    AddLog($"[{currentTime:F1}s] ²¾°Ê¿י₪J - H: {h:F1}, V: {v:F1}");
                }
            }
        }
        
        // °O¿‎¸ץֵD¿י₪J
        if (logJump)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                _spacePressed = true;
                totalSpacePressed++;
                AddLog($"[{currentTime:F1}s] ?? «צ₪U×ֵ¥ױֱה (¸ץֵD) #{totalSpacePressed}");
                Debug.Log($"?? [{currentTime:F1}s] «צ₪U×ֵ¥ױֱה¡Iֱ`­p¡G{totalSpacePressed} ¦¸");
            }
            
            if (Input.GetKeyUp(KeyCode.Space))
            {
                _spacePressed = false;
                AddLog($"[{currentTime:F1}s] ?? ©ס¶}×ֵ¥ױֱה");
            }
        }
        
        // °O¿‎·ֶ¹«¿י₪J
        if (logMouse)
        {
            if (Input.GetMouseButtonDown(1)) // ¥kֱה
            {
                _mouseRightPressed = true;
                totalMouseRightPressed++;
                AddLog($"[{currentTime:F1}s] ??? «צ₪U·ֶ¹«¥kֱה #{totalMouseRightPressed}");
                Debug.Log($"??? [{currentTime:F1}s] «צ₪U·ֶ¹«¥kֱה¡Iֱ`­p¡G{totalMouseRightPressed} ¦¸");
            }
            
            if (Input.GetMouseButtonUp(1))
            {
                _mouseRightPressed = false;
                AddLog($"[{currentTime:F1}s] ??? ©ס¶}·ֶ¹«¥kֱה");
            }
            
            // °O¿‎·ֶ¹«²¾°Ê¡]·ם«צ¦ם¥kֱה®ֹ¡^
            if (_mouseRightPressed)
            {
                float mouseX = Input.GetAxis("Mouse X");
                float mouseY = Input.GetAxis("Mouse Y");
                
                if ((Mathf.Abs(mouseX) > 0.1f || Mathf.Abs(mouseY) > 0.1f) && Time.frameCount % 30 == 0)
                {
                    AddLog($"[{currentTime:F1}s] ??? ·ֶ¹«²¾°Ê - X: {mouseX:F2}, Y: {mouseY:F2}");
                }
            }
        }
    }
    
    private void CheckKey(KeyCode key, ref bool keyState, ref int counter, string keyName, float time)
    {
        if (Input.GetKeyDown(key))
        {
            keyState = true;
            counter++;
            AddLog($"[{time:F1}s] ?? «צ₪U {keyName} ֱה #{counter}");
            Debug.Log($"?? [{time:F1}s] «צ₪U {keyName} ֱה¡Iֱ`­p¡G{counter} ¦¸");
        }
        
        if (Input.GetKeyUp(key))
        {
            keyState = false;
            AddLog($"[{time:F1}s] ?? ©ס¶} {keyName} ֱה");
        }
    }
    
    private void AddLog(string message)
    {
        _logEntries.Enqueue(message);
        
        // ­­¨מ°O¿‎¼ֶ¶q
        while (_logEntries.Count > maxLogEntries)
        {
            _logEntries.Dequeue();
        }
    }
    
    private void OnGUI()
    {
        if (!showOnScreen || !enableLogging) return;
        
        // ­I´÷®״
        int width = 500;
        int height = 450;
        GUI.Box(new Rect(10, 10, width, height), "«צֱה÷Êֵ¥°O¿‎¾¹");
        
        int y = 35;
        
        // ¼׀ֳD
        GUI.Label(new Rect(20, y, width - 20, 25), "שששששש ²־­p¸ך°T שששששש");
        y += 25;
        
        // ²־­p¸ך°T
        GUI.Label(new Rect(20, y, 200, 20), $"W ֱה«צ₪U: {totalWPressed} ¦¸");
        GUI.Label(new Rect(220, y, 200, 20), $"A ֱה«צ₪U: {totalAPressed} ¦¸");
        y += 22;
        
        GUI.Label(new Rect(20, y, 200, 20), $"S ֱה«צ₪U: {totalSPressed} ¦¸");
        GUI.Label(new Rect(220, y, 200, 20), $"D ֱה«צ₪U: {totalDPressed} ¦¸");
        y += 22;
        
        GUI.Label(new Rect(20, y, 200, 20), $"×ֵ¥ױֱה«צ₪U: {totalSpacePressed} ¦¸");
        GUI.Label(new Rect(220, y, 200, 20), $"·ֶ¹«¥kֱה: {totalMouseRightPressed} ¦¸");
        y += 30;
        
        // ·ם«e«צֱה×¬÷A
        GUI.Label(new Rect(20, y, width - 20, 25), "שששששש ·ם«e«צֱה×¬÷A שששששש");
        y += 25;
        
        string currentStatus = "«צ¦ם₪₪: ";
        bool anyPressed = false;
        
        if (_wPressed) { currentStatus += "W "; anyPressed = true; }
        if (_aPressed) { currentStatus += "A "; anyPressed = true; }
        if (_sPressed) { currentStatus += "S "; anyPressed = true; }
        if (_dPressed) { currentStatus += "D "; anyPressed = true; }
        if (_spacePressed) { currentStatus += "×ֵ¥ױ "; anyPressed = true; }
        if (_mouseRightPressed) { currentStatus += "·ֶ¹«¥kֱה "; anyPressed = true; }
        
        if (!anyPressed) currentStatus += "µL";
        
        GUI.Label(new Rect(20, y, width - 20, 20), currentStatus);
        y += 25;
        
        // ²¾°Ê¿י₪J­ָ
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        GUI.Label(new Rect(20, y, width - 20, 20), $"²¾°Ê¿י₪J - ₪פ¥­: {h:F1}, ««×½: {v:F1}");
        y += 30;
        
        // °O¿‎¦C×ם
        GUI.Label(new Rect(20, y, width - 20, 25), "שששששש ³ּ×ס×÷¿י₪J°O¿‎ שששששש");
        y += 25;
        
        _displayText.Clear();
        foreach (string entry in _logEntries)
        {
            _displayText.AppendLine(entry);
        }
        
        // ¨ֿ¥־ TextArea ֵד¥Ü°O¿‎¡]¥i±²°Ê¡^
        GUI.TextArea(new Rect(20, y, width - 40, height - y - 20), _displayText.ToString());
    }
    
    // ·ם²ױ¥ף°±¥־®ֹ¿י¥Xֱ`µ²
    private void OnDisable()
    {
        if (!enableLogging) return;
        
        Debug.Log("\nשששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששש");
        Debug.Log("?? «צֱה¿י₪J²־­pֱ`µ²");
        Debug.Log("שששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששש");
        Debug.Log($"W ֱהֱ`¦@«צ₪U: {totalWPressed} ¦¸");
        Debug.Log($"A ֱהֱ`¦@«צ₪U: {totalAPressed} ¦¸");
        Debug.Log($"S ֱהֱ`¦@«צ₪U: {totalSPressed} ¦¸");
        Debug.Log($"D ֱהֱ`¦@«צ₪U: {totalDPressed} ¦¸");
        Debug.Log($"×ֵ¥ױֱהֱ`¦@«צ₪U: {totalSpacePressed} ¦¸");
        Debug.Log($"·ֶ¹«¥kֱהֱ`¦@«צ₪U: {totalMouseRightPressed} ¦¸");
        Debug.Log("שששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששש\n");
    }
    
    // ₪½¶}₪ט×k¡G­«¸m²־­p
    [ContextMenu("­«¸m²־­p")]
    public void ResetStatistics()
    {
        totalWPressed = 0;
        totalAPressed = 0;
        totalSPressed = 0;
        totalDPressed = 0;
        totalSpacePressed = 0;
        totalMouseRightPressed = 0;
        _logEntries.Clear();
        
        Debug.Log("? ₪w­«¸m©ׂ¦³²־­p¸ך®ֶ");
    }
    
    // ₪½¶}₪ט×k¡G¿י¥X·ם«e²־­p
    [ContextMenu("¿י¥X²־­p³ר§i")]
    public void PrintStatistics()
    {
        Debug.Log("\nשששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששש");
        Debug.Log("?? ·ם«e«צֱה¿י₪J²־­p");
        Debug.Log("שששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששש");
        Debug.Log($"°ץ¦ז®ֹ¶¡: {Time.time - _startTime:F1} ¬ם");
        Debug.Log($"W ֱה: {totalWPressed} ¦¸");
        Debug.Log($"A ֱה: {totalAPressed} ¦¸");
        Debug.Log($"S ֱה: {totalSPressed} ¦¸");
        Debug.Log($"D ֱה: {totalDPressed} ¦¸");
        Debug.Log($"×ֵ¥ױֱה: {totalSpacePressed} ¦¸ ? ¸ץֵD");
        Debug.Log($"·ֶ¹«¥kֱה: {totalMouseRightPressed} ¦¸");
        Debug.Log("שששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששששש\n");
    }
}
