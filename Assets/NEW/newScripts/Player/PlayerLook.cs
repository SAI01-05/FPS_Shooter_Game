using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [Header("Camera Reference")]
    public Camera cam;

    [Header("Sensitivity Settings")]
    public float xSensitivity = 30f;
    public float ySensitivity = 30f;

    private float xRotation = 0f;

    /// <summary>
    /// Handles camera and player rotation based on input.
    /// </summary>
    /// <param name="input">Vector2 containing mouse/gamepad look input</param>
    public void ProcessLook(Vector2 input)
    {
        float mouseX = input.x;
        float mouseY = input.y;

        // Vertical rotation (camera pitch)
        xRotation -= mouseY * Time.deltaTime * ySensitivity;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Apply rotation to camera
        cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Horizontal rotation (player yaw)
        transform.Rotate(Vector3.up * mouseX * Time.deltaTime * xSensitivity);
    }
}