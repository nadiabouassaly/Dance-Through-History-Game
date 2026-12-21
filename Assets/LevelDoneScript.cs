using UnityEngine;
using UnityEngine.UI;

public class LevelDoneScript : MonoBehaviour
{
    public static bool gameFinished = false ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!gameFinished)
        return ;

        GameObject.Find("Settings_0").GetComponent<SpriteRenderer>().enabled = false ;
        GameObject.Find("Settings").GetComponent<Button>().interactable = false ;
        GetComponent<SpriteRenderer>().enabled = true ;

        GameObject.Find("Restart_0").GetComponent<SpriteRenderer>().enabled = true ;
        GameObject.Find("Restart").GetComponent<Button>().interactable = true ;
        GameObject.Find("Restart").GetComponent<Image>().raycastTarget = true ;

        AudioSource introSong = GameObject.Find("Audio Manager").GetComponent<AudioSource>() ;

        if(introSong.isPlaying == false)
        introSong.Play() ;

        int totalArrows = ArrowsMovement.totalArrows ;
        int hit = ArrowsMovement.correctArrows ;

        float score = (hit + totalArrows) * 100 ;
        
        if(score > 0)
        GameObject.Find("Score 1").GetComponent<SpriteRenderer>().enabled = true ;

        if(score >= 50)
        GameObject.Find("Score 2").GetComponent<SpriteRenderer>().enabled = true ;

        if(score >= 70)
        GameObject.Find("Score 3").GetComponent<SpriteRenderer>().enabled = true ;


        if(score >= 85)
        GameObject.Find("Score 4").GetComponent<SpriteRenderer>().enabled = true ;


        if(score >= 95)
        GameObject.Find("Score 5").GetComponent<SpriteRenderer>().enabled = true ;

    }
}
