using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MoveArrows : MonoBehaviour
{
    public static bool isMoving = false ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isMoving == true)
        {
            transform.position += Vector3.down * (Speed.speed+1) * Time.deltaTime;
        }

    }

    public void Move()
    {
        isMoving = true ;
    }  
}
