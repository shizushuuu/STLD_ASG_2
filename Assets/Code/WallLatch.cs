using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class WallLatch : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;

    [Header("Settings")]
    public float latchDistance = 2f;
    public LayerMask wallLayer;

    private CharacterController controller;
    private bool latched = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Press R to latch/unlatch
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (!latched)
                TryLatch();
            else
                ReleaseLatch();
        }
    }

    void TryLatch()
    {
        RaycastHit hit;

        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, latchDistance, wallLayer))
        {
            latched = true;
            controller.enabled = false;

            // Snap slightly away from the wall
            transform.position = hit.point + hit.normal * 0.5f;

            Debug.Log("Latched to wall!");
        }
    }

    void ReleaseLatch()
    {
        latched = false;
        controller.enabled = true;

        Debug.Log("Released from wall!");
    }
}