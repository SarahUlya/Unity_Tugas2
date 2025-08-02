using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Controller : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 8f;
    public Transform groundCheck;
    public LayerMask groundLayer;

    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Cek apakah menyentuh tanah (pakai sphere kecil)
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.1f, groundLayer);

        // Ambil input
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // Gerakan dalam world space (tidak terpengaruh rotasi player)
        Vector3 movement = (Vector3.right * moveX + Vector3.forward * moveZ).normalized;
        Vector3 newPosition = rb.position + movement * speed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }

    void Update()
    {
        // Kontrol rotasi
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            transform.rotation = Quaternion.Euler(0, 0, 0); // Berdiri
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            transform.rotation = Quaternion.Euler(0, 0, 90); // Tidur samping
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            transform.rotation = Quaternion.Euler(90, 0, 0); // Tidur depan
        }
        // Tekan R untuk bikin tegak lagi
        if (Input.GetKeyDown(KeyCode.R))
        {
            transform.rotation = Quaternion.identity;
        }


        // Lompatan
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}
