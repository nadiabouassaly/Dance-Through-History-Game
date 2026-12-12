using System;
using UnityEngine;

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
        GameObject firstPage = GameObject.Find("Intro Page 1_0") ;
        firstPage.GetComponent<SpriteRenderer>().enabled = true ;
    }
}
