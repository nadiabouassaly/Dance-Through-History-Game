using UnityEngine;

public class StartPage : MonoBehaviour
{
    SpriteRenderer[] renderers ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderers = GameObject.Find("Arrows Spots").GetComponentsInChildren<SpriteRenderer>() ;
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

            foreach (SpriteRenderer sr in renderers)
            {
                sr.enabled = true ;
            }

        }
    }

}
