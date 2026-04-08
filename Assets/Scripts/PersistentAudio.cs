using UnityEngine;

public class PersistentAudio : MonoBehaviour
{
    public static PersistentAudio instance;

    private void Awake()
    {
        // If another instance already exists, destroy this one
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Keep this audio object alive between scenes
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}