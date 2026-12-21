using System;
using UnityEngine;
using UnityEngine.UI;

public class homePage : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onClick(){
        gameObject.GetComponent<SpriteRenderer>().enabled = false;
        GameObject button = GameObject.Find("Button") ;
        button.SetActive(false) ;
        GameObject.Find("Skip").GetComponent<SpriteRenderer>().enabled = true ;
        GameObject.Find("SkipButton").GetComponent<Button>().interactable = true ;
    }
}
