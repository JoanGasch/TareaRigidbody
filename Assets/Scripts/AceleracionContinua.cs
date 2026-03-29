using UnityEngine;

public class AceleracionContinua : MonoBehaviour
{
    public float aceleracion = 50f;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 direccion = new Vector3(h, 0 , v);
        rb.AddForce(direccion * aceleracion, ForceMode.Acceleration);
    }
}
