using UnityEngine;
using UnityEngine.InputSystem;

public class LeftArrowDetection : MonoBehaviour
{
    private bool inRange = false ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.leftArrowKey.wasPressedThisFrame && inRange == true)
        {
            print("good job!") ;
            inRange = false ;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        GameObject arrow = other.gameObject ;
        
        if(arrow.transform.position.y >= -3.1 && arrow.transform.position.y <= -2.3)
        inRange = true ;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        inRange = false ;
    }

    
}
