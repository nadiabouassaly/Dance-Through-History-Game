using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class IntroPages : MonoBehaviour
{
    public SpriteRenderer[]pages ;
    private int currentPage = 0 ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame && SceneManager.GetActiveScene().name == "Home Page")
        {
            if(currentPage > 4)
            return ;

            pages[currentPage].enabled = false;
            currentPage++ ;

            if(currentPage == 4)
            {
                GameObject.Find("Al Dalouna").GetComponent<Button>().interactable = true ;
                GameObject.Find("Al Klashinkov").GetComponent<Button>().interactable = true ;
                GameObject.Find("Al Shamaliyeh").GetComponent<Button>().interactable = true ;

                GameObject.Find("Skip").GetComponent<SpriteRenderer>().enabled = false ;
                GameObject.Find("SkipButton").GetComponent<Button>().interactable = false ;

            }

            StartCoroutine(wait()) ;
        }

    }

    IEnumerator wait()
    {
        yield return new WaitForEndOfFrame() ;
    }

    public void AlDalouna()
    {
        SceneManager.LoadScene("Al Dalouna") ;
    }

    public void AlKlashinkov()
    {
        SceneManager.LoadScene("Al Klashinkov") ;
    }

    public void AlShamaliyeh()
    {
        SceneManager.LoadScene("Al Shammalyeh") ;
    }

    public void SkipIntro()
    {
        GameObject.Find("Intro Page 1_0").GetComponent<SpriteRenderer>().enabled = false ;
        GameObject.Find("Intro Page 2_0").GetComponent<SpriteRenderer>().enabled = false ;
        GameObject.Find("Intro Page 3_0").GetComponent<SpriteRenderer>().enabled = false ;
        GameObject.Find("Intro Page 4_0").GetComponent<SpriteRenderer>().enabled = false ;

        GameObject.Find("Al Dalouna").GetComponent<Button>().interactable = true ;
        GameObject.Find("Al Klashinkov").GetComponent<Button>().interactable = true ;
        GameObject.Find("Al Shamaliyeh").GetComponent<Button>().interactable = true ;

        GameObject.Find("Skip").GetComponent<SpriteRenderer>().enabled = false ;
        GameObject.Find("SkipButton").GetComponent<Button>().interactable = false ;


    }

    public void restartGameTransition()
    {
        GetComponent<SpriteRenderer>().enabled = true ;
        GameObject.Find("Restart").GetComponent<Button>().interactable = false ;

        GameObject.Find("Al Dalouna").GetComponent<Button>().interactable = true ;
        GameObject.Find("Al Klashinkov").GetComponent<Button>().interactable = true ;
        GameObject.Find("Al Shamaliyeh").GetComponent<Button>().interactable = true ;

        GameObject.Find("Al Klashinkov").GetComponent<Image>().raycastTarget = true ;
        GameObject.Find("Al Shamaliyeh").GetComponent<Image>().raycastTarget = true ; 
        GameObject.Find("Al Dalouna").GetComponent<Image>().raycastTarget = true ; 

    }
}
