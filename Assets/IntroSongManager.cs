using UnityEngine;

public class IntroSongManager : MonoBehaviour
{
    private AudioSource introSong ;
    private float originalVolume ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        introSong = GameObject.Find("Audio Manager").GetComponent<AudioSource>() ;
        originalVolume = 0.053f ;

        if(PlaySong.playing == false)
        introSong.volume = 0f ;

        else
        introSong.volume = originalVolume ;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void stopSong()
    {
        introSong.Stop() ;
    }

    public void buttonClick()
    {
        if (introSong.volume > 0)
            introSong.volume = 0f;
        else
            introSong.volume = originalVolume;
    }
}
