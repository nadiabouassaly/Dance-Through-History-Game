using System.Collections;
using UnityEditor;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class ArrowsMovement : MonoBehaviour
{
    public GameObject[] arrowsPrefab;

    private bool gameStarted = false ;
    private Vector2[] positions = {new Vector2(-6.37f, 5.76f), new Vector2(-4.109f, 5.76f), new Vector2(-2.125f, 5.76f), new Vector2(-0.004f, 5.76f)};

    private GameObject arrow; 
    private float timerToWait = 3 ;
    private float time = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime ;

        if(gameStarted == true && time >= timerToWait)
        {
            int index = Random.Range(0,4) ;
            arrow = Instantiate(arrowsPrefab[index], positions[index], Quaternion.identity) ;

            arrow.GetComponent<MoveArrows>().Move() ;

            time = 0 ;
        }

    }

    

    public void startGame()
    {
        gameStarted = true ;

        int index = Random.Range(0,4) ;
        arrow = Instantiate(arrowsPrefab[index], positions[index], Quaternion.identity) ;

        arrow.GetComponent<MoveArrows>().Move() ;

    }




}
