using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class WallLatch : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;
    public LayerMask wallLayer;

    [Header("Grapple Settings")]
    public float grappleDistance = 80f;
    public float grappleSpeed = 40f;
    public float stopDistance = 1f;

    [Header("Audio")]
    public AudioClip grappleFireSound;
    public AudioClip grappleReleaseSound;

    private CharacterController controller;
    private AudioSource audioSource;

    private bool grappling;
    private Vector3 grapplePoint;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame && !grappling)
        {
            TryGrapple();
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && grappling)
        {
            ReleaseGrapple();
        }

        if (grappling)
        {
            MoveToPoint();
        }
    }

    void TryGrapple()
    {
        if (Physics.Raycast(playerCamera.position, playerCamera.forward,
            out RaycastHit hit, grappleDistance, wallLayer))
        {
            grapplePoint = hit.point;
            grappling = true;

            // Play grapple fire sound
            if (grappleFireSound != null)
            {
                audioSource.PlayOneShot(grappleFireSound);
            }
        }
    }

    void MoveToPoint()
    {
        Vector3 direction = (grapplePoint - transform.position).normalized;

        controller.Move(direction * grappleSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, grapplePoint) <= stopDistance)
        {
            ReleaseGrapple();
        }
    }

    void ReleaseGrapple()
    {
        grappling = false;

        // Play release sound
        if (grappleReleaseSound != null)
        {
            audioSource.PlayOneShot(grappleReleaseSound);
        }
    }
}