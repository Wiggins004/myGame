using UnityEngine;

public class FrogController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float hopForce = 5f;
    public float hopCooldown = 1f;
    private bool canHop = true;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Move();
        if (Input.GetKeyDown(KeyCode.Space) && canHop)
        {
            Hop();
        }
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 moveDir = new Vector3(x, 0, z).normalized;
        transform.Translate(moveDir * moveSpeed * Time.deltaTime, Space.World);

        if (moveDir != Vector3.zero)
            transform.forward = moveDir;
    }

    void Hop()
    {
        rb.AddForce(Vector3.up * hopForce, ForceMode.Impulse);
        canHop = false;
        Invoke(nameof(ResetHop), hopCooldown);
    }

    void ResetHop()
    {
        canHop = true;
    }
}
