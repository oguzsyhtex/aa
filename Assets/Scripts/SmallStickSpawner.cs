using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmallStickSpawner : MonoBehaviour
{
    public GameObject smallStick;
    void Start()
    {
        
    }

    
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SmallStickSpawn();
        }
    }

    void SmallStickSpawn()
    {
        Instantiate(smallStick, transform.position, transform.rotation);
    }



}
