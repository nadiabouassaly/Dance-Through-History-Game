using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MenuScript : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Exit()
    {
        SceneManager.LoadScene("Home Page") ;
    }

    public void Resume()
    {
        GetComponent<SpriteRenderer>().enabled = false ;
        GameObject.Find("Restart").GetComponent<Button>().interactable = false ;
        GameObject.Find("Resume").GetComponent<Button>().interactable = false ;
        GameObject.Find("Exit").GetComponent<Button>().interactable = false ;

        MoveArrows.isMoving = true ;
        ArrowsMovement.gameStarted = true ;

        AudioSource music = GameObject.Find("Song").GetComponent<AudioSource>();
        music.UnPause() ;

    }

    public void onSettingsClick()
    {
        GetComponent<SpriteRenderer>().enabled = true;
        GameObject.Find("Restart").GetComponent<Button>().interactable = true;
        GameObject.Find("Resume").GetComponent<Button>().interactable = true ;
        GameObject.Find("Exit").GetComponent<Button>().interactable = true ;

        // GameObject.Find("Settings_0").GetComponent<Button>().interactable = false;

        MoveArrows.isMoving = false ;
        ArrowsMovement.gameStarted = false ;
        ArrowsMovement.wasPaused = true ;

        AudioSource music = GameObject.Find("Song").GetComponent<AudioSource>();

        if(music != null && music.isPlaying)
        music.Pause() ;
    }

    public void Restart()
    {
        GameObject[] arrows = GameObject.FindGameObjectsWithTag("Arrow");

        foreach (GameObject arrow in arrows)
        {
        Destroy(arrow);
        }

        AudioSource music = GameObject.Find("Song").GetComponent<AudioSource>();

        music.time = 0f ;
        music.Play() ;

        Animator anim = FindAnyObjectByType<Animator>() ;
        anim.SetInteger("currentStep", 1) ;

        GetComponent<SpriteRenderer>().enabled = false ;
        GameObject.Find("Restart").GetComponent<Button>().interactable = false ;
        GameObject.Find("Resume").GetComponent<Button>().interactable = false ;
        GameObject.Find("Exit").GetComponent<Button>().interactable = false ;

        MoveArrows.isMoving = true ;
        ArrowsMovement.gameStarted = true ;
    }
}
