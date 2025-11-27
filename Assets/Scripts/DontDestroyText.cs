using UnityEngine;

public class DontDestroyText : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject); // dieses GameObject bleibt über Szenenwechsel hinweg
    }

}
