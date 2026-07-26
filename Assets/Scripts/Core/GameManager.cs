using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class GameManager : Singleton<GameManager>
{
    [SerializeField] private float _gameDuration = 180f;

    public event Action<GameState>    OnStateChanged;
    public event Action<IDamageable>  OnBossSpawned;

    public GameState State { get; private set; }
    public bool IsPaused { get; private set; }
    public float ElapsedTime { get; private set; }
    public float GameDuration => _gameDuration;
    public int KillCount { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;
        ChangeState(GameState.Title);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && State == GameState.Playing)
            TogglePause();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (State == GameState.Title)
                ChangeState(GameState.Playing);
            else if (State == GameState.GameOver || State == GameState.Clear)
                Restart();
        }

        if (State == GameState.Playing && !IsPaused)
        {
            ElapsedTime += Time.deltaTime;
            if (ElapsedTime >= _gameDuration)
                ChangeState(GameState.Clear);
        }
    }

    public void ChangeState(GameState next)
    {
        if (State == next) return;
        State = next;
        IsPaused = false;
        Time.timeScale = next == GameState.LevelUpPaused ? 0f : 1f;
        OnStateChanged?.Invoke(next);
    }

    public void AddKill()
    {
        if (State != GameState.Playing) return;
        KillCount++;
    }

    public void NotifyBossSpawned(IDamageable boss) => OnBossSpawned?.Invoke(boss);

    public void TogglePause()
    {
        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
