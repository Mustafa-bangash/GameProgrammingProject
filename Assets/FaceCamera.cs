using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Transform mainCamera;

    void Start()
    {
        // Find the main camera in the scene
        if (Camera.main != null)
            mainCamera = Camera.main.transform;
    }

    void LateUpdate()
    {
        if (mainCamera != null)
        {
            // Force the UI to face the camera every frame
            transform.LookAt(transform.position + mainCamera.forward);
        }
    }
}
