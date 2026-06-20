using UnityEngine;

public class WaveDebugger : MonoBehaviour
{
    [SerializeField] private int _spawnCount = 3;

    private void OnGUI()
    {
        if (EnemySpawner.Instance == null) return;

        var style = new GUIStyle(GUI.skin.button) { fontSize = 18 };

        GUILayout.BeginArea(new Rect(10, 10, 220, 300));
        for (int i = 0; i < EnemySpawner.Instance.WaveCount; i++)
        {
            if (GUILayout.Button($"Wave {i} spawn x{_spawnCount}", style, GUILayout.Height(55)))
                EnemySpawner.Instance.SpawnFromWave(i, _spawnCount);
        }
        GUILayout.EndArea();
    }
}
