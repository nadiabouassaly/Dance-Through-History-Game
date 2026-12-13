using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class DownArrowDetect : MonoBehaviour
{
    private bool inRange = false ;
    public ParticleSystem particles;

    private GameObject arrow ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.downArrowKey.wasPressedThisFrame && inRange == true)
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

        if(arrow.transform.position.y >= -2.9 && arrow.transform.position.y <= -2.55)
        inRange = true ;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        inRange = false ;
    }


}
