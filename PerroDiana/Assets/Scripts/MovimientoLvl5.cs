using UnityEngine;

public class MovimientoLvl5 : MonoBehaviour
{
    public Rigidbody rb;
    public float velocidad = 10;
    public float fuerza = 10;
    // Start is called before the first frame update 
    void Start()
    {

    }

    // Update is called once per frame 
    void Update()
    {
        rb.AddForce(0, 0, velocidad * Time.deltaTime);
        if (Input.GetKey(KeyCode.RightArrow)) rb.AddForce(fuerza * Time.deltaTime, 0, 0);
        if (Input.GetKey(KeyCode.LeftArrow)) rb.AddForce(-fuerza * Time.deltaTime, 0, 0);
        if (Input.GetKey(KeyCode.P))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

    }
}
