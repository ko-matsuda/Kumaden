#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// デバッグ用：任意の難易度からテストプレイを開始するEditorウィンドウ
/// メニュー: KumaDen > Debug Play
/// </summary>
public class DebugDifficultyWindow : EditorWindow
{
    public const string PREF_KEY = "DebugStartStage";

    [MenuItem("KumaDen/Debug Play")]
    public static void Open()
    {
        var window = GetWindow<DebugDifficultyWindow>("Debug Play");
        window.minSize = new Vector2(260, 240);
    }

    private void OnGUI()
    {
        GUILayout.Space(8);
        EditorGUILayout.LabelField("ステージを選んでPlayを開始", EditorStyles.boldLabel);
        GUILayout.Space(6);

        EditorGUILayout.LabelField("Easy（昼）", EditorStyles.miniLabel);
        EditorGUILayout.BeginHorizontal();
        GUI.backgroundColor = new Color(0.5f, 1.0f, 0.5f);
        if (GUILayout.Button("▶ Stage 0 (Easy A)", GUILayout.Height(28))) StartDebugPlay(0);
        GUI.backgroundColor = new Color(0.4f, 0.9f, 0.4f);
        if (GUILayout.Button("▶ Stage 1 (Easy B)", GUILayout.Height(28))) StartDebugPlay(1);
        EditorGUILayout.EndHorizontal();

        GUILayout.Space(4);
        EditorGUILayout.LabelField("Normal（夕方）", EditorStyles.miniLabel);
        EditorGUILayout.BeginHorizontal();
        GUI.backgroundColor = new Color(1.0f, 0.75f, 0.3f);
        if (GUILayout.Button("▶ Stage 2 (Normal A)", GUILayout.Height(28))) StartDebugPlay(2);
        GUI.backgroundColor = new Color(0.9f, 0.65f, 0.25f);
        if (GUILayout.Button("▶ Stage 3 (Normal B)", GUILayout.Height(28))) StartDebugPlay(3);
        EditorGUILayout.EndHorizontal();

        GUILayout.Space(4);
        EditorGUILayout.LabelField("Hard（夜）", EditorStyles.miniLabel);
        EditorGUILayout.BeginHorizontal();
        GUI.backgroundColor = new Color(0.4f, 0.5f, 1.0f);
        if (GUILayout.Button("▶ Stage 4 (Hard A)", GUILayout.Height(28))) StartDebugPlay(4);
        GUI.backgroundColor = new Color(0.3f, 0.4f, 0.9f);
        if (GUILayout.Button("▶ Stage 5 (Hard B)", GUILayout.Height(28))) StartDebugPlay(5);
        EditorGUILayout.EndHorizontal();

        GUI.backgroundColor = Color.white;
        GUILayout.Space(8);
        EditorGUILayout.HelpBox("Playを停止するとデバッグステージは自動解除されます", MessageType.None);
    }

    private static void StartDebugPlay(int stage)
    {
        // 0は「未設定」と区別できないので+1して保存、DifficultyManager側で-1して記赉
        PlayerPrefs.SetInt(PREF_KEY, stage + 1);
        PlayerPrefs.Save();
        EditorApplication.isPlaying = true;
    }
}
#endif
