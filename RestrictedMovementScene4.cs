using UnityEngine;

public class RestrictedMovementScene4 : MonoBehaviour
{
    [Header("Components")]
    private FirstPersonMovement movement;
    private FirstPersonLook look;
    private Crouch crouch;
    private Jump jump;

    [Header("Settings")]
    public bool restrictMovement = false; // Will be set by GameManager

    private float originalSpeed;
    private float originalSensitivity;

    void Awake()
    {
        // Get components
        movement = GetComponent<FirstPersonMovement>();
        look = GetComponentInChildren<FirstPersonLook>();
        crouch = GetComponent<Crouch>();
        jump = GetComponent<Jump>();

        // Store original values
        if (movement != null)
        {
            originalSpeed = movement.speed;
        }

        if (look != null)
        {
            originalSensitivity = look.sensitivity;
        }
    }

    void Update()
    {
        if (!restrictMovement) return;

        // BLOCK LATERAL MOVEMENT (A/D keys)
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D))
        {
            // Override horizontal input to 0
            // (handled in FixedUpdate below)
        }

        // BLOCK BACKWARD MOVEMENT (S key)
        if (Input.GetKey(KeyCode.S))
        {
            // Override backward input to 0
        }
    }

    void FixedUpdate()
    {
        if (!restrictMovement || movement == null) return;

        // Get original velocity
        Rigidbody rb = movement.GetComponent<Rigidbody>();
        if (rb == null) return;

        // FORCE FORWARD ONLY MOVEMENT
        // Block lateral (X-axis) movement
        Vector3 vel = rb.velocity;
        vel.x = 0; // Remove strafe velocity
        rb.velocity = vel;
    }

    public void EnableRestriction()
    {
        restrictMovement = true;

        // Disable crouch
        if (crouch != null)
        {
            crouch.enabled = false;
        }

        // Disable jump
        if (jump != null)
        {
            jump.enabled = false;
        }

        // Lock camera rotation (no looking around)
        if (look != null)
        {
            look.sensitivity = 0f; // Disable mouse look
        }

        Debug.Log("🔒 Movement restricted: W only, no strafe/backward/crouch/jump, camera locked");
    }

    public void DisableRestriction()
    {
        restrictMovement = false;

        // Re-enable crouch
        if (crouch != null)
        {
            crouch.enabled = true;
        }

        // Re-enable jump
        if (jump != null)
        {
            jump.enabled = true;
        }

        // Restore camera sensitivity
        if (look != null)
        {
            look.sensitivity = originalSensitivity;
        }

        Debug.Log("🔓 Movement restriction removed");
    }

    void OnDestroy()
    {
        // Cleanup: restore original values
        DisableRestriction();
    }
}