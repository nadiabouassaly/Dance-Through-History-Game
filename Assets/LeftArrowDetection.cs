using UnityEngine;
using UnityEngine.InputSystem;

public class LeftArrowDetection : MonoBehaviour
{
    private bool inRange = false ;

    private GameObject arrow ;

    public ParticleSystem particles ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.leftArrowKey.wasPressedThisFrame && inRange == true)
        {
            ParticleSystem effect = Instantiate(particles, arrow.transform.position, Quaternion.identity) ;
            effect.Play() ;
            inRange = false ;

            Destroy(arrow) ;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        arrow = other.gameObject ;
        
        if(arrow.transform.position.y >= -2.9 && arrow.transform.position.y <= -2.6)
        inRange = true ;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        inRange = false ;
    }

    
}
