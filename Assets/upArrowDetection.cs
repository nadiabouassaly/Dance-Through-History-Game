using UnityEngine;
using UnityEngine.InputSystem;

public class upArrowDetection : MonoBehaviour
{
    private bool inRange = false ;

    private GameObject arrow ;

    public ParticleSystem particles ;

    private float timerToWait = 2 ;
    private float time = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ParticleSystem effect ;

        if(Keyboard.current.upArrowKey.wasPressedThisFrame && inRange == true)
        {
            effect = Instantiate(particles, arrow.transform.position, Quaternion.identity) ;

            effect.Play() ;

            time += Time.deltaTime ;

            inRange = false ;

            Destroy(arrow) ;
        }

        


    }

    void OnTriggerStay2D(Collider2D other)
    {
        arrow = other.gameObject ;

        if(arrow.transform.position.y >= -3 && arrow.transform.position.y <= -2.5)
        inRange = true ;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        inRange = false ;
    }


}
