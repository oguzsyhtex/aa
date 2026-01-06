using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    public float targetSize = 3f;
    public float zoomSpeed = 2f;
    private bool isZooming = false;

    private Camera cam;
    
    void Start()
    {
        cam = Camera.main;
    }

    
    void Update()
    {
        if (isZooming)
        {
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, Time.deltaTime * zoomSpeed);
        }
    }

    public void StartZoom()
    {
        isZooming = true;
    }



}
