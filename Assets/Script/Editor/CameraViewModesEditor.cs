using UnityEngine;
using UnityEditor;

/// <summary>
/// CameraViewModes 的編輯器擴充
/// 提供視覺化的視角切換按鈕和即時預覽
/// </summary>
[CustomEditor(typeof(CameraViewModes))]
public class CameraViewModesEditor : Editor
{
    private CameraViewModes _target;

    private void OnEnable()
    {
        _target = (CameraViewModes)target;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("快速視角切換", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("在 Play 模式中，點擊下方按鈕可即時切換視角", MessageType.Info);

        // 視角切換按鈕
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("?? 第三人稱跟隨", GUILayout.Height(40)))
        {
            if (Application.isPlaying)
            {
                _target.ApplyViewMode(CameraViewModes.ViewMode.ThirdPersonFollow);
            }
            else
            {
                EditorUtility.DisplayDialog("提示", "請在 Play 模式中使用此功能", "確定");
            }
        }

        if (GUILayout.Button("?? 第三人稱固定", GUILayout.Height(40)))
        {
            if (Application.isPlaying)
            {
                _target.ApplyViewMode(CameraViewModes.ViewMode.ThirdPersonFixed);
            }
            else
            {
                EditorUtility.DisplayDialog("提示", "請在 Play 模式中使用此功能", "確定");
            }
        }
        
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("??? 第一人稱", GUILayout.Height(40)))
        {
            if (Application.isPlaying)
            {
                _target.ApplyViewMode(CameraViewModes.ViewMode.FirstPerson);
            }
            else
            {
                EditorUtility.DisplayDialog("提示", "請在 Play 模式中使用此功能", "確定");
            }
        }

        if (GUILayout.Button("??? 俯視視角", GUILayout.Height(40)))
        {
            if (Application.isPlaying)
            {
                _target.ApplyViewMode(CameraViewModes.ViewMode.TopDown);
            }
            else
            {
                EditorUtility.DisplayDialog("提示", "請在 Play 模式中使用此功能", "確定");
            }
        }
        
        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button("?? 肩後視角", GUILayout.Height(40)))
        {
            if (Application.isPlaying)
            {
                _target.ApplyViewMode(CameraViewModes.ViewMode.ThirdPersonShoulder);
            }
            else
            {
                EditorUtility.DisplayDialog("提示", "請在 Play 模式中使用此功能", "確定");
            }
        }

        EditorGUILayout.Space(10);

        // 顯示當前狀態
        if (Application.isPlaying)
        {
            EditorGUILayout.LabelField("遊戲運行狀態", EditorStyles.boldLabel);
            
            var viewModeProperty = serializedObject.FindProperty("viewMode");
            EditorGUILayout.LabelField("當前視角", viewModeProperty.enumDisplayNames[viewModeProperty.enumValueIndex]);
            
            // 檢查攝影機狀態
            var cinemachineCamera = FindObjectsByType<Unity.Cinemachine.CinemachineCamera>(FindObjectsSortMode.None);
            bool found = false;
            foreach (var cam in cinemachineCamera)
            {
                if (cam.Follow == _target.transform)
                {
                    found = true;
                    EditorGUILayout.LabelField("攝影機狀態", "? 已連接");
                    if (GUILayout.Button("選擇攝影機物件"))
                    {
                        Selection.activeGameObject = cam.gameObject;
                        EditorGUIUtility.PingObject(cam.gameObject);
                    }
                    break;
                }
            }
            
            if (!found)
            {
                EditorGUILayout.HelpBox("找不到追蹤此角色的 Cinemachine Camera", MessageType.Warning);
            }
        }
        else
        {
            EditorGUILayout.HelpBox("進入 Play 模式以使用快速切換功能", MessageType.Info);
        }

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("視角說明", EditorStyles.boldLabel);
        
        var selectedMode = (CameraViewModes.ViewMode)serializedObject.FindProperty("viewMode").enumValueIndex;
        ShowModeDescription(selectedMode);

        // 預設值按鈕
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("快速設定預設值", EditorStyles.boldLabel);
        
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("動作遊戲"))
        {
            ApplyActionGamePreset();
        }
        if (GUILayout.Button("射擊遊戲"))
        {
            ApplyShooterPreset();
        }
        if (GUILayout.Button("策略遊戲"))
        {
            ApplyStrategyPreset();
        }
        EditorGUILayout.EndHorizontal();
    }

    private void ShowModeDescription(CameraViewModes.ViewMode mode)
    {
        string description = mode switch
        {
            CameraViewModes.ViewMode.ThirdPersonFollow => 
                "第三人稱跟隨：攝影機會跟著角色旋轉，適合動作冒險遊戲",
            CameraViewModes.ViewMode.ThirdPersonFixed => 
                "第三人稱固定：攝影機不跟隨旋轉，只看向角色，適合休閒遊戲",
            CameraViewModes.ViewMode.FirstPerson => 
                "第一人稱視角：攝影機在角色頭部位置，適合 FPS 遊戲",
            CameraViewModes.ViewMode.TopDown => 
                "俯視視角：從上方俯視角色，適合 MOBA/策略遊戲",
            CameraViewModes.ViewMode.ThirdPersonShoulder => 
                "肩後視角：攝影機在右肩後方，適合第三人稱射擊",
            _ => "未知視角模式"
        };
        
        EditorGUILayout.HelpBox(description, MessageType.Info);
    }

    private void ApplyActionGamePreset()
    {
        serializedObject.FindProperty("viewMode").enumValueIndex = (int)CameraViewModes.ViewMode.ThirdPersonFollow;
        serializedObject.FindProperty("thirdPersonDistance").floatValue = 5f;
        serializedObject.FindProperty("thirdPersonHeight").floatValue = 2.5f;
        serializedObject.FindProperty("followCharacterRotation").boolValue = true;
        serializedObject.FindProperty("positionDamping").floatValue = 1f;
        serializedObject.FindProperty("rotationDamping").floatValue = 0.7f;
        serializedObject.ApplyModifiedProperties();
        
        Debug.Log("[CameraViewModes] 已套用動作遊戲預設值");
    }

    private void ApplyShooterPreset()
    {
        serializedObject.FindProperty("viewMode").enumValueIndex = (int)CameraViewModes.ViewMode.ThirdPersonShoulder;
        serializedObject.FindProperty("thirdPersonDistance").floatValue = 4f;
        serializedObject.FindProperty("thirdPersonHeight").floatValue = 2.2f;
        serializedObject.FindProperty("followCharacterRotation").boolValue = true;
        serializedObject.FindProperty("positionDamping").floatValue = 0.5f;
        serializedObject.FindProperty("rotationDamping").floatValue = 0.3f;
        serializedObject.ApplyModifiedProperties();
        
        Debug.Log("[CameraViewModes] 已套用射擊遊戲預設值");
    }

    private void ApplyStrategyPreset()
    {
        serializedObject.FindProperty("viewMode").enumValueIndex = (int)CameraViewModes.ViewMode.TopDown;
        serializedObject.FindProperty("topDownHeight").floatValue = 15f;
        serializedObject.FindProperty("topDownDistance").floatValue = 10f;
        serializedObject.FindProperty("positionDamping").floatValue = 0.8f;
        serializedObject.ApplyModifiedProperties();
        
        Debug.Log("[CameraViewModes] 已套用策略遊戲預設值");
    }
}
