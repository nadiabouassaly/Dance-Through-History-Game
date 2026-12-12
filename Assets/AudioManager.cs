using UnityEditor.Rendering;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public AudioSource music;
    public float startTime = 35f;

    private static MusicPlayer instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (!music.isPlaying)
        {
            music.time = startTime;
            music.Play();
        }
    }

    public void StopMusic()
    {
        music.Stop();
    }
}
