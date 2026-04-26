using UnityEngine;

[RequireComponent(typeof(Collider))]
public class StarTarget : MonoBehaviour
{
    [Header("Visual Feedback")]
    [SerializeField] private GameObject collectVFXPrefab;
    [SerializeField] private AudioClip collectSound;

    [Header("Movement")]
    [SerializeField] private float driftSpeed = 0.5f;
    [SerializeField] private float bobAmplitude = 0.3f;
    [SerializeField] private float bobFrequency = 1.5f;

    private Vector3 startPos;
    private float bobOffset;

    void Start()
    {
        startPos = transform.position;
        bobOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        // Покачивание вверх-вниз
        float bob = Mathf.Sin(Time.time * bobFrequency + bobOffset) * bobAmplitude;
        transform.position = startPos + new Vector3(0f, bob, 0f);

        // Медленное вращение
        transform.Rotate(0f, 0f, driftSpeed * 10f * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Можно собирать только в окне бита
        if (RhythmController.Instance != null && !RhythmController.Instance.IsBeatWindowActive)
        {
            // Промах — не в бит. Можно добавить штраф или просто игнорировать.
            Debug.Log("Missed the beat!");
            return;
        }

        Collect();
    }

    void Collect()
    {
        // VFX
        if (collectVFXPrefab != null)
        {
            Instantiate(collectVFXPrefab, transform.position, Quaternion.identity);
        }

        // Звук
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }

        Debug.Log("Star collected! +1");

        Destroy(gameObject);
    }
}

