using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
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
}
