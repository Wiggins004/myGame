using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class LilyPadFloat : MonoBehaviour
{
    public float floatStrength = 0.01f;
    public float floatSpeed = 0.6f;
    public float tiltAmount = 2f;

    private Rigidbody rb;
    private float startY;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startY = rb.position.y;
    }

    void FixedUpdate()
    {
        // Gentle vertical bob using physics
        float targetY = startY + Mathf.Sin(Time.time * floatSpeed) * floatStrength;
        float deltaY = targetY - rb.position.y;
        rb.AddForce(Vector3.up * deltaY * 50f, ForceMode.Force);

        // Tilt for visual effect
        float tiltX = Mathf.Sin(Time.time * floatSpeed * 0.8f) * tiltAmount;
        float tiltZ = Mathf.Cos(Time.time * floatSpeed * 0.9f) * tiltAmount;
        rb.MoveRotation(Quaternion.Euler(tiltX, rb.rotation.eulerAngles.y, tiltZ));
    }
}

