using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollision : MonoBehaviour
{
    public Canvas gameOverCanvas;
    private Rigidbody playerRigidbody;

    private void Start()
    {
        playerRigidbody = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Enemy"))
        {
            Debug.Log("Activando men� de muerte...");
            gameOverCanvas.gameObject.SetActive(true);
            playerRigidbody.linearVelocity = Vector3.zero;
            playerRigidbody.isKinematic = true;
            {
                gameOverCanvas.gameObject.SetActive(true);
            }
        }
    }
}
