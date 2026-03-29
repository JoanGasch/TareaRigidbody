using UnityEngine;

public class MovimientoAdelante : MonoBehaviour
{
    public float fuerza = 100f;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForce(transform.forward * fuerza, ForceMode.Force);
        }
    }
}
