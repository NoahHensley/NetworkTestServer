using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 5, -10);
    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (target == null) return;

        // Match the target's position exactly
        transform.position = new Vector3(target.position.x, target.position.y, transform.position.z);
    }
}
