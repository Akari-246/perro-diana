using UnityEngine;
using TMPro;
using System.Collections;

public class SquidGame : MonoBehaviour
{
    public TMP_Text contadorTexto;  
    public Canvas penalizacionCanvas; 
    public Rigidbody playerRigidbody; 

    private int contador = 3;
    //private bool puedeMoverse = true;
    private bool jugadorDentro = false;
    private Coroutine contadorCoroutine;

    void Start()
    {
        penalizacionCanvas.gameObject.SetActive(false); 
        contadorTexto.text = ""; 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorDentro = true;
            if (contadorCoroutine == null)
            {
                contadorCoroutine = StartCoroutine(ContadorRegresivo());
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorDentro = false;
            if (contadorCoroutine != null)
            {
                StopCoroutine(contadorCoroutine);
                contadorCoroutine = null;
            }
            contadorTexto.text = ""; // Ocultar el contador
        }
    }

    IEnumerator ContadorRegresivo()
    {
        while (jugadorDentro)
        {
            //puedeMoverse = true;

            // Cuenta atras
            for (contador = 3; contador > 0; contador--)
            {
                contadorTexto.text = contador.ToString();
                yield return new WaitForSeconds(1f);
            }

            contadorTexto.text = "Para";
            //puedeMoverse = false;

            // Verificar si el jugador está en movimiento
            yield return new WaitForSeconds(0.1f);
            if (playerRigidbody.linearVelocity.magnitude > 0.1f)
            {
                penalizacionCanvas.gameObject.SetActive(true);
                playerRigidbody.linearVelocity = Vector3.zero;
                playerRigidbody.isKinematic = true;
                {
                    penalizacionCanvas.gameObject.SetActive(true);
                }
            }

            // Esperar 2 segundos antes de reiniciar el ciclo
            yield return new WaitForSeconds(2f);
        }

        contadorCoroutine = null; // Resetear la variable cuando el jugador salga
    }
}
