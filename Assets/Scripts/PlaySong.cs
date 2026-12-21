using UnityEngine;

public class PlaySong : MonoBehaviour
{
    public static bool playing = true ;

    private AudioSource music ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playing)
        {
            GameObject.Find("Music").GetComponent<SpriteRenderer>().enabled = true;
            
        }

        else
        {
            GameObject.Find("Music").GetComponent<SpriteRenderer>().enabled = false ;
        }

        music = GetComponent<AudioSource>() ;
    }

    // Update is called once per frame
    void Update()
    {
        if(playing == false)
        {
            music.mute = true;
        }

        else
        music.mute = false ;

        float currentTime = music.time ;

        if(currentTime >= music.clip.length - 3.5f)
        ArrowsMovement.gameStarted = false ;

        if(currentTime == music.clip.length)
        {
            LevelDoneScript.gameFinished = true ;
        }

    }

    public void playSong()
    {
        music.Play() ;
    }

    public void buttonClicked()
    {
        if (playing)
        {
            playing = false ;
            GameObject.Find("Music").GetComponent<SpriteRenderer>().enabled = false ;
        }

        else
        {
            playing = true ;
            GameObject.Find("Music").GetComponent<SpriteRenderer>().enabled = true ;
        }
    }

}
