using UnityEngine;

public class SoundEffectManager : MonoBehaviour
{
    public static SoundEffectManager Instance { get; private set; }

    public float minPitch = 0.8f;  // Untere Grenze für zufällige Pitch
    public float maxPitch = 1.2f;  // Obere Grenze für zufällige Pitch

    [SerializeField] private AudioClip buttonClickSound;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void PlayClickSound()
    {
        PlaySound(buttonClickSound);
    }

    public void PlaySound(AudioClip clip)
    {
        // Temporäres GameObject erstellen
        GameObject tempGO = new GameObject("TempAudio");
        tempGO.transform.position = Camera.main.transform.position;

        AudioSource aSource = tempGO.AddComponent<AudioSource>();
        aSource.clip = clip;

        // Zufällige Pitch setzen
        aSource.pitch = Random.Range(minPitch, maxPitch);

        aSource.Play();

        // Objekt nach Ende des Clips zerstören
        Destroy(tempGO, clip.length / aSource.pitch);
    }
}
