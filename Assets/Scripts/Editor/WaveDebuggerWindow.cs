using UnityEditor;
using UnityEngine;

public class WaveDebuggerWindow : EditorWindow
{
    [SerializeField] private int _spawnCount = 3;

    private bool _wasReady;
    private PlayerController _player;
    private UpgradeData[] _upgrades;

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

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Upgrades", EditorStyles.boldLabel);

        if (_player == null)
        {
            var go = GameObject.FindWithTag(Tags.Player);
            if (go != null) go.TryGetComponent(out _player);
        }

        if (_player == null)
        {
            EditorGUILayout.HelpBox("PlayerController를 찾는 중입니다...", MessageType.Info);
            return;
        }

        _upgrades = Resources.LoadAll<UpgradeData>("Upgrades");

        foreach (var upgrade in _upgrades)
        {
            string label = string.IsNullOrEmpty(upgrade.DisplayName) ? upgrade.name : upgrade.DisplayName;
            if (GUILayout.Button(label, GUILayout.Height(30)))
                UpgradeService.Apply(upgrade, _player);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Boss", EditorStyles.boldLabel);

        if (BossSpawner.Instance == null)
        {
            EditorGUILayout.HelpBox("BossSpawner.Instance를 찾는 중입니다...", MessageType.Info);
        }
        else if (BossSpawner.Instance.IsSpawned)
        {
            EditorGUILayout.HelpBox("보스가 이미 스폰되었습니다.", MessageType.Info);
        }
        else if (GUILayout.Button("Spawn Boss", GUILayout.Height(30)))
        {
            BossSpawner.Instance.ForceSpawn();
        }
    }
}
