using UnityEditor.Rendering;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public float startTime = 35f;
    private bool playing = true ;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        GetComponent<AudioSource>().time = startTime;
    }

    void Update()
    {
        if(playing == false)
        {
            GetComponent<AudioSource>().mute = true;
        }

        else
        GetComponent<AudioSource>().mute = false ;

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
