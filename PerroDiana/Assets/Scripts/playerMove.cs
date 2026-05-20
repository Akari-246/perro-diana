using UnityEngine;

public class playerMove : MonoBehaviour
{
    public Rigidbody rb;
    public float speed = 5f; //para la velocidad

    void Start()
    {
    }
void Update()
    {
        rb.AddForce(0, 0, 200 * Time.deltaTime);

        //Input.GetKey(KeyCode.LeftShift);
        //Input.GetKey("tecla");

        float moveHorizontal = Input.GetAxis("Horizontal"); //establece valor de 1 - -1 (pilla la tecla a y w / arriba y abajo por defecto por unity)
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveHorizontal * speed, rb.linearVelocity.y, moveVertical * speed); //esto lo que hace es permitir que la bola se mueva, (ej se mueve horizontalmente por la velocidad que le de unity por defecto)

        rb.linearVelocity = movement; //para asignarle la velocidad al objeto 
    }
}
