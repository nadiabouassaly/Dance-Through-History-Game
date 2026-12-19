using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class DownArrowDetect : MonoBehaviour
{
    private bool inRange = false ;
    public ParticleSystem particles;

    private GameObject arrow ;

    public Animator animator ;

    private string animatorName ;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animatorName = animator.gameObject.name;
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.downArrowKey.wasPressedThisFrame && inRange == true)
        {
            ArrowsMovement.correctArrows++ ;
            
            int current = animator.GetInteger("currentStep") ;

            if(animatorName == "Mother" && current != 7)
            {
                animator.SetInteger("currentStep", current+1); 
            }

            else if(animatorName != "Mother" && current != 5)
            {
                animator.SetInteger("currentStep", current+1); 
            }

            else
            {
                animator.SetInteger("currentStep", 1) ;
            }

            Debug.Log("Animator name: " + animatorName);
            Debug.Log("Current step: " + current);            
            
            ParticleSystem effect = Instantiate(particles, arrow.transform.position, Quaternion.identity) ;
            effect.Play() ;
            inRange = false ;

            Destroy(arrow) ;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        arrow = other.gameObject ;

        if(arrow.transform.position.y >= -3.1 && arrow.transform.position.y <= -2.3)
        inRange = true ;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        inRange = false ;
    }


}
