using System.Collections;
using UnityEditor;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class ArrowsMovement : MonoBehaviour
{
    public GameObject[] arrowsPrefab;

    private bool gameStarted = false ;
    private Vector2[] positions ;
    private GameObject arrow; 
    private float timerToWait = 2 ;
    private float time = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Transform parent = GameObject.Find("Arrows Spots").transform;

        positions = new Vector2[parent.childCount];

        for (int i = 0; i < parent.childCount; i++)
        {
            positions[i] = new Vector2(parent.GetChild(i).position.x, 5.76f);
        }
    }

    // Update is called once per frame
    void Update()
    {

        if(Speed.speed == 1.5)
        {
            print("less time") ;
            timerToWait = 1.5f ;
        }

        if(Speed.speed == 2)
        {
            print("even less") ;
            timerToWait = 1f ;
        }
        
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
    }




}
