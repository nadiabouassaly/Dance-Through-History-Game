using UnityEngine;

public class PlaySong : MonoBehaviour
{
    private bool playing = true ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(playing == false)
        {
            GetComponent<AudioSource>().mute = true;
        }

        else
        GetComponent<AudioSource>().mute = false ;

    }

    public void playSong()
    {
        GetComponent<AudioSource>().Play() ;

    }

    public void buttonClicked()
    {

        print("music button clicked") ;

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
