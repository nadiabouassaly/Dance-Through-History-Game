using UnityEngine;

public class StartPage : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void transition()
    {
        if(gameObject.GetComponent<SpriteRenderer>().enabled == true)
        {
            gameObject.GetComponent<SpriteRenderer>().enabled = false ;
            Destroy(GameObject.Find("Canvas (1)")) ;
        }
    }

}
