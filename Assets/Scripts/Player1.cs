using UnityEngine;

public class Player1 : MonoBehaviour
{
    public float movespeed = 5f;
    public float jumpforce = 6f;
    public float extraGravity = 3f;
    private Rigidbody rb;
    private Vector3 movement;
    private bool isGrounded = true;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        movement.x = 0;
        movement.z = 0;
        if (Input.GetKey(KeyCode.A))
            movement.x = -1;
        if (Input.GetKey(KeyCode.D))
            movement.x = 1;
        if (Input.GetKey(KeyCode.W))
            movement.z = 1;
        if (Input.GetKey(KeyCode.S))
            movement.z = -1;

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpforce, ForceMode.Impulse);
            isGrounded = false;
        }
        if (rb.linearVelocity.y < 0)
        {
            rb.AddForce(Physics.gravity * extraGravity, ForceMode.Acceleration);
        }
    }
    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * movespeed * Time.fixedDeltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}