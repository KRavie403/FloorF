using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class AudioDirector : MonoBehaviourSingleton<AudioDirector>
{
    private const int VOICE_COUNT = 8;
    private const int FOUR = 4;
    private const float SEMITONES_PER_OCTAVE = 12f;
    private const float RESULT_PITCH_STEP = 0.05f;
    private const int RUMOR_BELIEF = 3;
    private const int SPREAD_BELIEF = 6;
    private const int TRUE_BELIEF = 9;
    private const float DETUNE_LOW = -1f;
    private const float DETUNE_MID = -0.5f;
    private const float DETUNE_HIGH = -0.2f;
    private const float MUSIC_FADE_SECONDS = 1f;
    private const string EFFECT_KEY = "FloorF.EffectVolume";
    private const string MUSIC_KEY = "FloorF.MusicVolume";
    private const float CHECK_IN_VOLUME = 0.45f;
    private const float CHECK_IN_DING_VOLUME = 0.4f;
    private const float LUCKY_VOLUME = 0.55f;

    // Major scale degrees for digits 0 to 9, in semitones from the base bell tone.
    private static readonly List<int> DIGIT_SEMITONES = new List<int> { 0, 2, 4, 5, 7, 9, 11, 12, 14, 16 };

    [Header("Project")]
    [SerializeField]
    private List<AudioClip> _clips = new List<AudioClip>();

    [SerializeField]
    private float _effectVolume = 0.8f;

    [Header("Project - Music")]
    [SerializeField]
    private AudioClip _dayMusic;

    [SerializeField]
    private AudioClip _nightMusic;

    [SerializeField]
    private AudioClip _endingMusic;

    [SerializeField]
    private float _musicVolume = 0.45f;

    [Header("Project - Ambience")]
    [SerializeField]
    private AudioClip _dayAmbience;

    [SerializeField]
    private AudioClip _nightAmbience;

    [SerializeField]
    private float _ambienceVolume = 0.3f;

    private readonly List<AudioSource> _voices = new List<AudioSource>();
    private AudioSource _loop;
    private AudioSource _music;
    private AudioSource _ambience;
    private float _effectSetting = 1f;
    private float _musicSetting = 1f;
    private Tween _musicTween;
    private Tween _ambienceTween;
    private int _nextVoice;
    private int _revealCount;

    public float EffectSetting => _effectSetting;
    public float MusicSetting => _musicSetting;

    protected override void Awake()
    {
        base.Awake();
        _effectSetting = PlayerPrefs.GetFloat(EFFECT_KEY, 1f);
        _musicSetting = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        for (int i = 0; i < VOICE_COUNT; i++)
        {
            _voices.Add(CreateSource(false));
        }

        _loop = CreateSource(true);
        _music = CreateSource(true);
        _ambience = CreateSource(true);
    }

    private void OnEnable()
    {
        GameFlow.Instance.OnCheckedIn += PlayCheckIn;
        GameFlow.Instance.OnUnscrewStarted += PlayUnscrew;
        GameFlow.Instance.OnDigitChanged += PlayDigitChanged;
        GameFlow.Instance.OnCaught += PlayCaught;
        GameFlow.Instance.OnNearMiss += PlayNearMiss;
        GameFlow.Instance.OnUnscrewHeldChanged += SetScrewLoop;
        GameFlow.Instance.OnStateChanged += PlayState;
    }

    private void OnDisable()
    {
        _musicTween?.Kill();
        _ambienceTween?.Kill();
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }
    }

    public void Play(ESound sound)
    {
        Play(sound, 1f, 1f);
    }

    public bool HasClip(ESound sound)
    {
        int index = (int)sound;
        return index < _clips.Count && _clips[index] != null;
    }

    public void Play(ESound sound, float pitch, float volume)
    {
        int index = (int)sound;
        if (index >= _clips.Count || _clips[index] == null)
        {
            return;
        }

        AudioSource voice = _voices[_nextVoice];
        _nextVoice = (_nextVoice + 1) % _voices.Count;
        voice.Stop();
        voice.clip = _clips[index];
        voice.pitch = pitch;
        voice.volume = _effectVolume * _effectSetting * volume;
        voice.Play();
    }

    public void SetEffectSetting(float setting)
    {
        _effectSetting = Mathf.Clamp01(setting);
        PlayerPrefs.SetFloat(EFFECT_KEY, _effectSetting);
        _loop.volume = _effectVolume * _effectSetting;
    }

    public void SetMusicSetting(float setting)
    {
        _musicSetting = Mathf.Clamp01(setting);
        PlayerPrefs.SetFloat(MUSIC_KEY, _musicSetting);
        _musicTween?.Kill();
        _ambienceTween?.Kill();
        _music.volume = _musicVolume * _musicSetting;
        _ambience.volume = _ambienceVolume * _musicSetting;
    }

    public void PlayDigit(int digit, int belief)
    {
        float semitones = DIGIT_SEMITONES[digit] + (digit == FOUR ? GetFourDetune(belief) : 0f);
        Play(ESound.BellTone, Mathf.Pow(2f, semitones / SEMITONES_PER_OCTAVE), 1f);
    }

    public void PlayResult(EStayResult result)
    {
        float pitch = 1f + _revealCount * RESULT_PITCH_STEP;
        _revealCount++;
        Play(GetResultSound(result), pitch, result == EStayResult.Lucky ? LUCKY_VOLUME : 1f);
    }

    public void SetLoop(ESound sound, bool isPlaying)
    {
        int index = (int)sound;
        if (!isPlaying || index >= _clips.Count)
        {
            _loop.Stop();
            return;
        }

        _loop.clip = _clips[index];
        _loop.volume = _effectVolume * _effectSetting;
        _loop.Play();
    }

    private AudioSource CreateSource(bool isLoop)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = isLoop;
        source.spatialBlend = 0f;
        return source;
    }

    private void PlayCheckIn(int roomIndex)
    {
        Play(ESound.GuestPlace, 1f, CHECK_IN_VOLUME);
        Play(ESound.ElevatorDing, 1f, CHECK_IN_DING_VOLUME);
    }

    private void PlayUnscrew(int roomIndex)
    {
        Play(ESound.Screw);
    }

    private void SetScrewLoop(bool isHeld)
    {
        SetLoop(ESound.Screw, isHeld);
    }

    private void PlayNearMiss(int roomIndex)
    {
        Play(ESound.Calm);
    }

    private void PlayDigitChanged(int roomIndex, int position, char digit)
    {
        Play(ESound.PlateFlip);
        if (char.IsDigit(digit))
        {
            PlayDigit(digit - '0', GameFlow.Instance.Belief);
        }
    }

    private void PlayCaught(int roomIndex)
    {
        Play(ESound.Suspicion);
    }

    private void PlayState(EGameState state)
    {
        SetMusic(GetMusic(state));
        SetAmbience(GetAmbience(state));
        switch (state)
        {
            case EGameState.NightReveal:
                _revealCount = 0;
                Play(ESound.LightsOut);
                break;
            case EGameState.NightResult:
                NightResult result = GameFlow.Instance.LastResult;
                if (!result.IsCaught)
                {
                    Play(result.IsSuccess ? ESound.NightSuccess : ESound.NightFail);
                }

                break;
        }
    }

    private AudioClip GetMusic(EGameState state)
    {
        switch (state)
        {
            case EGameState.Title:
            case EGameState.Planning:
                return _dayMusic;
            case EGameState.NightReveal:
            case EGameState.NightResult:
                return _nightMusic;
            case EGameState.Ending:
                return _endingMusic;
            default:
                return null;
        }
    }

    private AudioClip GetAmbience(EGameState state)
    {
        switch (state)
        {
            case EGameState.Title:
            case EGameState.Planning:
                return _dayAmbience;
            case EGameState.NightReveal:
            case EGameState.NightResult:
                return _nightAmbience;
            default:
                return null;
        }
    }

    private void SetMusic(AudioClip clip)
    {
        if (IsSameClip(_music, clip))
        {
            return;
        }

        _musicTween?.Kill();
        _musicTween = Crossfade(_music, clip, _musicVolume * _musicSetting);
    }

    private void SetAmbience(AudioClip clip)
    {
        if (IsSameClip(_ambience, clip))
        {
            return;
        }

        _ambienceTween?.Kill();
        _ambienceTween = Crossfade(_ambience, clip, _ambienceVolume * _musicSetting);
    }

    private static bool IsSameClip(AudioSource source, AudioClip clip)
    {
        return source.clip == clip && (source.isPlaying || clip == null);
    }

    private static Tween Crossfade(AudioSource source, AudioClip clip, float volume)
    {
        Sequence sequence = DOTween.Sequence();
        sequence.Append(source.DOFade(0f, MUSIC_FADE_SECONDS));
        sequence.AppendCallback(() =>
        {
            source.clip = clip;
            if (clip == null)
            {
                source.Stop();
                return;
            }

            source.Play();
        });
        if (clip != null)
        {
            sequence.Append(source.DOFade(volume, MUSIC_FADE_SECONDS));
        }

        return sequence;
    }

    private static float GetFourDetune(int belief)
    {
        if (belief >= TRUE_BELIEF)
        {
            return 0f;
        }

        if (belief >= SPREAD_BELIEF)
        {
            return DETUNE_HIGH;
        }

        return belief >= RUMOR_BELIEF ? DETUNE_MID : DETUNE_LOW;
    }

    private static ESound GetResultSound(EStayResult result)
    {
        switch (result)
        {
            case EStayResult.Jackpot:
                return ESound.Jackpot;
            case EStayResult.Lucky:
                return ESound.Lucky;
            case EStayResult.Scared:
                return ESound.Scared;
            default:
                return ESound.Calm;
        }
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnCheckedIn -= PlayCheckIn;
        GameFlow.Instance.OnUnscrewStarted -= PlayUnscrew;
        GameFlow.Instance.OnDigitChanged -= PlayDigitChanged;
        GameFlow.Instance.OnCaught -= PlayCaught;
        GameFlow.Instance.OnNearMiss -= PlayNearMiss;
        GameFlow.Instance.OnUnscrewHeldChanged -= SetScrewLoop;
        GameFlow.Instance.OnStateChanged -= PlayState;
    }
}
