using UnityEngine;

public class Plataforma : MonoBehaviour
{
    //para que una plataforma se mueva --> puntos de referencia y una variable para la velocidad
    public GameObject[] puntos;
    public float platVel = 3;
    private int puntosIndex = 0;

    // Update is called once per frame
    void Update()
    {
        MovePlatform();
    }

    void MovePlatform()
    {
        //comprobar la distancia entre la plataforma y los puntos que le pongas
        if (Vector3.Distance(transform.position,puntos[puntosIndex].transform.position) < 0.3f)
        {
            puntosIndex++;

            if (puntosIndex >= puntos.Length)
            {
                puntosIndex = 0;
            }
        }

        transform.position = Vector3.MoveTowards(transform.position, puntos[puntosIndex].transform.position, platVel*Time.deltaTime); //moverse hacia una direccion, el deltatime unifica los frames para que vaya a la misma velicidad
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.SetParent(transform);
        }
    }

    /// por tema de que el objeto solo puede estar subido a la plataforma si es su hijo los siguientes metodos lo que
    /// hacen es convertir al objeto en hijo de la plataforma si lo toca y desactivarlo si no lo toca
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionExit(Collision collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.SetParent(null);
        }
    }

}
