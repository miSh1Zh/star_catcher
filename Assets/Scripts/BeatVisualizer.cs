using UnityEngine;
using Cinemachine;

public class BeatVisualizer : MonoBehaviour
{
    [Header("Cinemachine Noise")]
    [SerializeField] private CinemachineVirtualCamera virtualCamera;
    [SerializeField] private float noiseAmplitude = 1.5f;
    [SerializeField] private float noiseFrequency = 0.1f;

    private CinemachineBasicMultiChannelPerlin noise;

    void Start()
    {
        if (virtualCamera == null)
            virtualCamera = GetComponent<CinemachineVirtualCamera>();

        if (virtualCamera != null)
            noise = virtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();

        if (RhythmController.Instance != null)
        {
            RhythmController.Instance.OnBeatWindowOpen.AddListener(OnBeatOpen);
            RhythmController.Instance.OnBeatWindowClose.AddListener(OnBeatClose);
        }
    }

    void OnBeatOpen()
    {
        if (noise != null)
            noise.m_AmplitudeGain = noiseAmplitude;
    }

    void OnBeatClose()
    {
        if (noise != null)
            noise.m_AmplitudeGain = 0f;
    }

    void OnDestroy()
    {
        if (RhythmController.Instance != null)
        {
            RhythmController.Instance.OnBeatWindowOpen.RemoveListener(OnBeatOpen);
            RhythmController.Instance.OnBeatWindowClose.RemoveListener(OnBeatClose);
        }
    }
}

