using UnityEngine;
using UnityEditor;
using Unity.Cinemachine;

/// <summary>
/// Cinemachine 設置編輯器擴充
/// 在角色物件的 Inspector 中提供快速設置按鈕
/// </summary>
[CustomEditor(typeof(CinemachineSetupHelper))]
public class CinemachineSetupHelperEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("快速設置", EditorStyles.boldLabel);

        CinemachineSetupHelper helper = (CinemachineSetupHelper)target;

        // 按鈕：立即建立攝影機
        if (GUILayout.Button("?? 立即建立/更新 Cinemachine 攝影機", GUILayout.Height(30)))
        {
            if (!Application.isPlaying)
            {
                // 編輯模式下建立攝影機
                CreateCinemachineCameraInEditor(helper);
            }
            else
            {
                // Play 模式下使用腳本的方法
                helper.SetupCinemachineCamera();
            }
        }

        EditorGUILayout.Space(5);

        // 顯示狀態資訊
        var existingCamera = FindCinemachineCameraForTarget(helper.transform);
        if (existingCamera != null)
        {
            EditorGUILayout.HelpBox(
                $"? 已找到追蹤此角色的 Cinemachine 攝影機:\n{existingCamera.name}",
                MessageType.Info);

            if (GUILayout.Button("選擇該攝影機"))
            {
                Selection.activeGameObject = existingCamera.gameObject;
                EditorGUIUtility.PingObject(existingCamera.gameObject);
            }
        }
        else
        {
            EditorGUILayout.HelpBox(
                "尚未設置 Cinemachine 攝影機\n點擊上方按鈕快速建立",
                MessageType.Warning);
        }

        // 檢查 Main Camera 的 Brain
        EditorGUILayout.Space(5);
        var mainCamera = Camera.main;
        if (mainCamera != null)
        {
            var brain = mainCamera.GetComponent<CinemachineBrain>();
            if (brain == null)
            {
                EditorGUILayout.HelpBox("主攝影機缺少 CinemachineBrain 組件！", MessageType.Warning);
                if (GUILayout.Button("新增 CinemachineBrain 到主攝影機"))
                {
                    Undo.AddComponent<CinemachineBrain>(mainCamera.gameObject);
                    Debug.Log("[CinemachineSetup] 已新增 CinemachineBrain 到主攝影機");
                }
            }
            else
            {
                EditorGUILayout.HelpBox("? 主攝影機已有 CinemachineBrain", MessageType.Info);
            }
        }
        else
        {
            EditorGUILayout.HelpBox("場景中找不到主攝影機 (Main Camera)！", MessageType.Error);
        }
    }

    private void CreateCinemachineCameraInEditor(CinemachineSetupHelper helper)
    {
        // 檢查是否已有攝影機
        var existingCamera = FindCinemachineCameraForTarget(helper.transform);
        if (existingCamera != null)
        {
            if (!EditorUtility.DisplayDialog(
                "攝影機已存在",
                $"已經有 Cinemachine 攝影機 '{existingCamera.name}' 在追蹤此角色。\n是否要更新其設定？",
                "更新設定", "取消"))
            {
                return;
            }

            // 更新現有攝影機
            UpdateCinemachineCamera(existingCamera, helper);
            Debug.Log($"[CinemachineSetup] 已更新 Cinemachine 攝影機: {existingCamera.name}");
            Selection.activeGameObject = existingCamera.gameObject;
            return;
        }

        // 建立新攝影機
        GameObject vcamObject = new GameObject($"CM {helper.gameObject.name} Camera");
        Undo.RegisterCreatedObjectUndo(vcamObject, "Create Cinemachine Camera");

        var cinemachineCamera = Undo.AddComponent<CinemachineCamera>(vcamObject);
        cinemachineCamera.Follow = helper.transform;
        cinemachineCamera.LookAt = helper.transform;
        cinemachineCamera.Priority.Value = 10;

        var followComponent = Undo.AddComponent<CinemachineFollow>(vcamObject);
        var rotationComposer = Undo.AddComponent<CinemachineRotationComposer>(vcamObject);

        UpdateCinemachineCamera(cinemachineCamera, helper);

        // 確保主攝影機有 Brain
        var mainCamera = Camera.main;
        if (mainCamera != null)
        {
            var brain = mainCamera.GetComponent<CinemachineBrain>();
            if (brain == null)
            {
                Undo.AddComponent<CinemachineBrain>(mainCamera.gameObject);
                Debug.Log("[CinemachineSetup] 已自動新增 CinemachineBrain 到主攝影機");
            }
        }

        Selection.activeGameObject = vcamObject;
        EditorGUIUtility.PingObject(vcamObject);
        Debug.Log($"[CinemachineSetup] ? 成功建立 Cinemachine 攝影機: {vcamObject.name}");
    }

    private void UpdateCinemachineCamera(CinemachineCamera cinemachineCamera, CinemachineSetupHelper helper)
    {
        var followComponent = cinemachineCamera.GetComponent<CinemachineFollow>();
        if (followComponent != null)
        {
            // 使用反射獲取私有欄位的值
            var followOffsetField = typeof(CinemachineSetupHelper).GetField("followOffset",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var followDampingField = typeof(CinemachineSetupHelper).GetField("followDamping",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (followOffsetField != null && followDampingField != null)
            {
                Vector3 offset = (Vector3)followOffsetField.GetValue(helper);
                float damping = (float)followDampingField.GetValue(helper);

                Undo.RecordObject(followComponent, "Update Cinemachine Follow");
                followComponent.FollowOffset = offset;
                followComponent.TrackerSettings.PositionDamping = new Vector3(damping, damping, damping);
            }
        }

        var rotationComposer = cinemachineCamera.GetComponent<CinemachineRotationComposer>();
        if (rotationComposer != null)
        {
            var rotationDampingField = typeof(CinemachineSetupHelper).GetField("rotationDamping",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (rotationDampingField != null)
            {
                float damping = (float)rotationDampingField.GetValue(helper);
                Undo.RecordObject(rotationComposer, "Update Rotation Composer");
                rotationComposer.Damping = new Vector3(damping, damping, 0);
            }
        }

        EditorUtility.SetDirty(cinemachineCamera);
    }

    private CinemachineCamera FindCinemachineCameraForTarget(Transform target)
    {
        var allCameras = FindObjectsByType<CinemachineCamera>(FindObjectsSortMode.None);
        foreach (var cam in allCameras)
        {
            if (cam.Follow == target)
            {
                return cam;
            }
        }
        return null;
    }
}
