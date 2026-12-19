using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class IntroPageTransition : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {

            GetComponent<SpriteRenderer>().enabled = false ;

            // StartCoroutine(EnableClicks());
                GameObject.Find("Button 1").GetComponent<Button>().interactable = true ;
                GameObject.Find("Button 1.5").GetComponent<Button>().interactable = true ;
                GameObject.Find("Button 2").GetComponent<Button>().interactable = true ;

                Destroy(this.gameObject) ;

        }
    }

}
