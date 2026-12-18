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

    public float collisionRadius = 0.2f;
    public float collisionOffset = 0.1f;
    public float cameraSmoothSpeed = 10f;
    public LayerMask collisionLayers = ~0;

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

    void LateUpdate()
    {
        Vector3 origin = cameraPivot.position;
        Vector3 direction = -cameraPivot.forward;

        float targetDistance = cameraDistance;

        // Kiểm tra vật cản giữa nhân vật và camera
        if (Physics.SphereCast(
            origin,
            collisionRadius,
            direction,
            out RaycastHit hit,
            cameraDistance,
            collisionLayers,
            QueryTriggerInteraction.Ignore))
        {
            targetDistance = Mathf.Max(
                0.1f,
                hit.distance - collisionOffset
            );
        }

        // Làm camera di chuyển mượt mà
        Vector3 targetPosition = cameraPivot.position
                               + direction * targetDistance;

        mainCamera.position = Vector3.Lerp(
            mainCamera.position,
            targetPosition,
            Time.deltaTime * cameraSmoothSpeed
        );

        mainCamera.rotation = cameraPivot.rotation;
    }
}
