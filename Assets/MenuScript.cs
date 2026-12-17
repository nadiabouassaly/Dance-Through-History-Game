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
    }

    public void onSettingsClick()
    {
        GetComponent<SpriteRenderer>().enabled = true;
        GameObject.Find("Restart").GetComponent<Button>().interactable = true;
        GameObject.Find("Resume").GetComponent<Button>().interactable = true ;
        GameObject.Find("Exit").GetComponent<Button>().interactable = true ;

        GameObject.Find("Settings_0").GetComponent<Button>().interactable = false;
    }
}
