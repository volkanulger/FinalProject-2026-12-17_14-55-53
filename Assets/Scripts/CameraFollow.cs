using UnityEngine;

// Camera
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float minX = -5f;   // Left
    public float maxX = 5f;    // Right
    public float smooth = 5f;

    // Follow
    void LateUpdate()
    {
        // Clamp
        float x = Mathf.Clamp(target.position.x, minX, maxX);
        Vector3 newPos = new Vector3(x, transform.position.y, transform.position.z);
        // Smooth
        transform.position = Vector3.Lerp(transform.position, newPos, smooth * Time.deltaTime);
    }
}
