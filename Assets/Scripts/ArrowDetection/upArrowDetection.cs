using UnityEngine;
using UnityEngine.InputSystem;

public class upArrowDetection : MonoBehaviour
{
    private bool inRange = false ;

    private GameObject arrow ;

    public ParticleSystem particles ;

    private float timerToWait = 2 ;
    private float time = 0;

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
        ArrowsMovement.correctArrows++ ;

        ParticleSystem effect ;

        if(Keyboard.current.upArrowKey.wasPressedThisFrame && inRange == true)
        {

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

        if(arrow.transform.position.y >= -3.1 && arrow.transform.position.y <= -2.3)
        inRange = true ;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        inRange = false ;
    }


}
