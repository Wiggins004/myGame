using UnityEngine;

public class MothFlight : MonoBehaviour
{
    public Transform target;        // Lamp post to orbit
    public float radius = 2f;       // Orbit radius
    public float speed = 1f;        // Orbit speed
    public float height = 2f;       // Base hover height
    public float bobAmplitude = 0.2f; // Max up/down movement
    public float bobSpeed = 2f;       // Speed of bobbing

    private float angle;            // Orbit angle
    private float bobOffset;        // Random phase for vertical motion
    private float orbitOffset;      // Random starting angle for each moth

    void Start()
    {
        // Each moth starts at a slightly different orbit angle
        orbitOffset = Random.Range(0f, Mathf.PI * 2f);
        angle = orbitOffset;

        // Each moth has a random phase for bobbing
        bobOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        if (target == null) return;

        // Increment orbit angle
        angle += speed * Time.deltaTime;

        // Circular orbit position
        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        // Randomized bobbing (unique per moth)
        float yOffset = Mathf.Sin(Time.time * bobSpeed + bobOffset) * bobAmplitude;

        // Apply final position
        Vector3 newPos = target.position + new Vector3(x, height + yOffset, z);
        transform.position = newPos;

        // Flight direction (tangent to orbit, flattened)
        Vector3 flightDir = new Vector3(-Mathf.Sin(angle), 0f, Mathf.Cos(angle)).normalized;

        // Apply rotation offset to match model forward
        transform.rotation = Quaternion.LookRotation(flightDir, Vector3.up) * Quaternion.Euler(-90f, 0f, 0f);
    }
}
