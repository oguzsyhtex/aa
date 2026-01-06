using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TargetScoreScript : MonoBehaviour
{
    public GameObject targetScoreText;
    private bool hasStarted = false;
    
    void Start()
    {
        targetScoreText.SetActive(true);
    }

    
    void Update()
    {
        if (!hasStarted&&Input.GetMouseButtonDown(0))
        {
            hasStarted = true;
            targetScoreText.SetActive(false);
        }
    }
}
