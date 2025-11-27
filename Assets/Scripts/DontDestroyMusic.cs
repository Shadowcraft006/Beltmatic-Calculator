using UnityEngine;

public class DontDestroyMusic : MonoBehaviour
{
    private static DontDestroyMusic instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // bleibt bestehen über Scene-Wechsel
        }
        else
        {
            Destroy(gameObject); // verhindert doppelten Sound, falls du zurück in eine Szene kommst
        }
    }
}
