using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    public Transform playerBody;
    public Transform cameraPivot;
    public Transform mainCamera;

    public float mouseSensitivity = 100f;
    public float cameraDistance = 4f;

    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        mainCamera.localPosition = new Vector3(0, 0, -cameraDistance);
        mainCamera.localRotation = Quaternion.identity;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Xoay camera lên xuống
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -65f, 65f);

        cameraPivot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Xoay toàn bộ nhân vật trái phải
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
