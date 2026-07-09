using UnityEngine;

public class PlayerPushPower : MonoBehaviour
{
    [Header("Physics Settings")]
    [Tooltip("How hard the player can push physical objects.")]
    public float pushPower = 2.0f;

    [Header("Layer Restriction Settings")]
    [Tooltip("The name of the layer used for locked doors/puzzles that shouldn't budge.")]
    public string lockedLayerName = "LockedObject";

    // Unity automatically calls this when the Character Controller collides with a collider
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // 1. REJECT LOCKED OBJECT LAYER IMMEDIATELY
        if (hit.gameObject.layer == LayerMask.NameToLayer(lockedLayerName))
        {
            return; // Exit out right away. The door remains an immovable wall!
        }

        Rigidbody body = hit.collider.attachedRigidbody;

        // Condition checks: ensure it has a rigidbody and isn't static
        if (body == null || body.isKinematic)
        {
            return;
        }

        // We don't want to push objects downward below the floor
        if (hit.moveDirection.y < -0.3f)
        {
            return;
        }

        // Calculate push direction based on player movement vector
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        // Apply the force vector directly to the door's hinge rigidbody at the impact point
        body.linearVelocity = pushDir * pushPower;
    }
}