using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    [SerializeField] private AudioSource _bgmSource;
    [SerializeField] private AudioSource _sfxSource;

    [SerializeField] private AudioClip _bgmClip;
    [SerializeField] private AudioClip _bossBgmClip;
    [SerializeField] private AudioClip _fireClip;
    [SerializeField] private AudioClip _bossFireClip;
    [SerializeField] private AudioClip _impactClip;
    [SerializeField] private AudioClip _pickupClip;
    [SerializeField] private AudioClip _levelupClip;
    [SerializeField] private AudioClip _gameoverClip;
    [SerializeField] private AudioClip _clearClip;

    [SerializeField] private float _combatSfxVolumeScale = 1.5f;

    private bool _bossActive;

    private void OnEnable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnStateChanged += HandleStateChanged;
        GameManager.Instance.OnBossSpawned  += HandleBossSpawned;
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnStateChanged -= HandleStateChanged;
        GameManager.Instance.OnBossSpawned  -= HandleBossSpawned;
    }

    public void PlayFireSfx()     => _sfxSource.PlayOneShot(_fireClip, _combatSfxVolumeScale);
    public void PlayBossFireSfx() => _sfxSource.PlayOneShot(_bossFireClip, _combatSfxVolumeScale);
    public void PlayImpactSfx()   => _sfxSource.PlayOneShot(_impactClip, _combatSfxVolumeScale);
    public void PlayPickupSfx()   => _sfxSource.PlayOneShot(_pickupClip);

    private void HandleStateChanged(GameState state)
    {
        switch (state)
        {
            case GameState.Playing:
                PlayBgm(_bossActive ? _bossBgmClip : _bgmClip);
                break;
            case GameState.LevelUpPaused:
                _sfxSource.PlayOneShot(_levelupClip);
                break;
            case GameState.GameOver:
                _bgmSource.Stop();
                _sfxSource.PlayOneShot(_gameoverClip);
                break;
            case GameState.Clear:
                _bgmSource.Stop();
                _sfxSource.PlayOneShot(_clearClip);
                break;
        }
    }

    private void HandleBossSpawned(IDamageable boss)
    {
        _bossActive = true;
        PlayBgm(_bossBgmClip);
    }

    private void PlayBgm(AudioClip clip)
    {
        if (_bgmSource.clip == clip && _bgmSource.isPlaying) return;
        _bgmSource.clip = clip;
        _bgmSource.loop = true;
        _bgmSource.Play();
    }
}
