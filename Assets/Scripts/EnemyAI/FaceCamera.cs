using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (mainCamera == null)
            return;

        // keeps the flat enemy artwork facing the player's camera
        transform.rotation = Quaternion.LookRotation(
            mainCamera.transform.forward,
            mainCamera.transform.up
        );
    }
}