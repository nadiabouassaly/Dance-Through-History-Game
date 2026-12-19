using System.Collections;
using UnityEditor;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class ArrowsMovement : MonoBehaviour
{
    public GameObject[] arrowsPrefab;

    public static bool gameStarted = false ;
    private Vector2[] positions ;
    private GameObject arrow; 
    private float timerToWait = 1.5f ;
    private float time = 0;

    public static int totalArrows = 0 ;
    public static int correctArrows = 0 ;

    public static int currentPage = 1 ;
    public static bool wasPaused = false ;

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

    }

    IEnumerator SpawnArrows()
    {
        if(Speed.speed == 1.5)
        {
            timerToWait = 1f ;
        }

        if(Speed.speed == 2)
        {
            timerToWait = 1f ;
        }

        while (true)
        {
            yield return new WaitUntil(() => gameStarted);

            if (wasPaused)
            {
                yield return new WaitForSeconds(0.5f);
                wasPaused = false;
            }

            int index = Random.Range(0,4) ;
            arrow = Instantiate(arrowsPrefab[index], positions[index], Quaternion.identity) ;
            totalArrows++ ;
            arrow.GetComponent<MoveArrows>().Move() ;

            yield return new WaitForSeconds(timerToWait);
        }
    }

    public void startGame()
    {
        gameStarted = true ;
        StartCoroutine(SpawnArrows()) ;
    }

}
