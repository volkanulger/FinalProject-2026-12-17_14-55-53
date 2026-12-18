using UnityEngine;

// Parallax
public class Parallax : MonoBehaviour
{
    public Transform cam;
    public float parallaxEffect;   // Speed
    float startPos;
    float length;

    // Start
    void Start()
    {
        startPos = transform.position.x;
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    // Move
    void LateUpdate()
    {
        float distance = cam.position.x * parallaxEffect;
        transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);

        // Loop
        float temp = cam.position.x * (1 - parallaxEffect);
        if (temp > startPos + length)
        {
            startPos = startPos + length;
        }
        else if (temp < startPos - length)
        {
            startPos = startPos - length;
        }
    }
}
