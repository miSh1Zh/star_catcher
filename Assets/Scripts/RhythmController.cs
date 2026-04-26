using UnityEngine;
using UnityEngine.Events;

public class RhythmController : MonoBehaviour
{
    [Header("Music Settings")]
    [SerializeField] private float bpm = 120f;
    [SerializeField] private float windowDuration = 0.25f;
    [SerializeField] private float preBeatGlowTime = 0.1f;

    [Header("Events")]
    public UnityEvent OnBeatWindowOpen;
    public UnityEvent OnBeatWindowClose;
    public UnityEvent OnBeatHit;

    private AudioSource audioSource;
    private float beatInterval;
    private double nextBeatTime;
    private bool wasInWindow;

    public static RhythmController Instance { get; private set; }
    public bool IsBeatWindowActive { get; private set; }
    public float TimeToNextBeat { get; private set; }

    void Awake()
    {
        // Синглтон
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Start()
    {
        beatInterval = 60f / bpm;
        audioSource.Play();
        nextBeatTime = AudioSettings.dspTime + beatInterval;
    }

    void Update()
    {
        if (!audioSource.isPlaying) return;

        double currentTime = AudioSettings.dspTime;
        TimeToNextBeat = (float)(nextBeatTime - currentTime);

        // Проверка: мы в окне сбора?
        bool inWindow = Mathf.Abs(TimeToNextBeat) <= windowDuration;

        if (inWindow && !wasInWindow)
        {
            IsBeatWindowActive = true;
            OnBeatWindowOpen?.Invoke();
        }
        else if (!inWindow && wasInWindow)
        {
            IsBeatWindowActive = false;
            OnBeatWindowClose?.Invoke();
        }

        wasInWindow = inWindow;

        // Переход к следующему биту
        if (currentTime >= nextBeatTime)
        {
            nextBeatTime += beatInterval;
            OnBeatHit?.Invoke();
        }
    }

    // Для UI: насколько мы близко к следующему биту (0 = только что был бит, 1 = сейчас будет)
    public float GetBeatProgress01()
    {
        if (beatInterval <= 0) return 0;
        float progress = 1f - (TimeToNextBeat / beatInterval);
        return Mathf.Clamp01(progress % 1f);
    }
}

