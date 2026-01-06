using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BigCircleManager : MonoBehaviour
{
    public float speed;
    private int direction = 1;

    
    void Update()
    {
        transform.Rotate(0, 0, speed * direction* Time.deltaTime);
    }

    public void MaybeChangeDirection(float chance = 0.5f)
    {
        if (SceneManager.GetActiveScene().name != "GameScene 2")
        return;

        float random = Random.value;
        if (random<chance)
        {
            direction *= -1;
        }
    }



}
