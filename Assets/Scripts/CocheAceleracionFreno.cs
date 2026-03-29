using UnityEngine;

public class CocheAceleracionFreno : MonoBehaviour
{
    public float fuerzaAceleracion = 100f;
    public float fuerzaFrenado = 50f;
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
            rb.AddForce(transform.forward * fuerzaAceleracion);
        }
        
        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForce(-transform.forward * fuerzaFrenado);
        }
    }
}
