using UnityEditor;
using UnityEngine;

public class WaveDebuggerWindow : EditorWindow
{
    [SerializeField] private int _spawnCount = 3;

    private bool _wasReady;

    [MenuItem("Window/Wave Debugger")]
    private static void ShowWindow()
    {
        var window = GetWindow<WaveDebuggerWindow>();
        window.titleContent = new GUIContent("Wave Debugger");
    }

    private void OnInspectorUpdate()
    {
        bool ready = Application.isPlaying && EnemySpawner.Instance != null;
        if (ready != _wasReady)
        {
            _wasReady = ready;
            Repaint();
        }
    }

    private void OnGUI()
    {
        _spawnCount = Mathf.Max(1, EditorGUILayout.IntField("Spawn Count", _spawnCount));

        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Play 모드에서만 사용할 수 있습니다.", MessageType.Info);
            return;
        }
        if (EnemySpawner.Instance == null)
        {
            EditorGUILayout.HelpBox("EnemySpawner.Instance를 찾는 중입니다...", MessageType.Info);
            return;
        }

        for (int i = 0; i < EnemySpawner.Instance.WaveCount; i++)
        {
            if (GUILayout.Button($"Wave {i} spawn x{_spawnCount}", GUILayout.Height(30)))
                EnemySpawner.Instance.SpawnFromWave(i, _spawnCount);
        }
    }
}
