using TMPro;
using UnityEngine;

public class HudPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _killText;

    private void Update()
    {
        float remaining = Mathf.Max(0f, GameManager.Instance.GameDuration - GameManager.Instance.ElapsedTime);
        int m = (int)(remaining / 60);
        int s = (int)(remaining % 60);
        _timerText.text = $"Time : {m:00}:{s:00}";
        _killText.text  = $": {GameManager.Instance.KillCount}";
    }
}
