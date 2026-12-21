using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Speed : MonoBehaviour
{
    public static float speed = 0 ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setSpeedToOne()
    {
        print("one") ;
        speed = 1.0f ;
    }

    public void setSpeedToOneFive()
    {
        speed = 1.5f ;
    }

    public void setSpeedToTwo()
    {
        print("speed 2 clicked") ;
        speed = 2.0f ;
    }

    public void transition()
    {
        
        gameObject.GetComponent<SpriteRenderer>().enabled = false ;
        GameObject.Find("Start_page").GetComponent<SpriteRenderer>().enabled = true ;
        Destroy(GameObject.Find("Canvas")) ;
        GameObject.Find("Start").gameObject.GetComponent<Button>().interactable = true ;
    }
}
