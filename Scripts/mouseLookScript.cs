using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mouseLookScript : MonoBehaviour
{
    public float mouseSpeed = 100f;
    public Transform playerBody;
    public float xRotation = 0f;
    public float yRotation = 0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSpeed * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSpeed * Time.deltaTime;
        xRotation += mouseX;
        yRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        xRotation = Mathf.Clamp(-90f, yRotation,  90f);
        transform.localRotation = Quaternion.Euler(yRotation, xRotation, 0f);
        playerBody.Rotate(Vector3.up * mouseY);
        //Physics.CheckSphere;

    }
}
