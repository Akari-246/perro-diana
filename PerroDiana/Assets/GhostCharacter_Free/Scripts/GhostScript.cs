using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class EnemyAI : MonoBehaviour
{
    public Transform player; 
    public float speed = 1f; 
    private Animator anim;
    private NavMeshAgent agent;
    public Canvas gameOverCanvas;
    public Rigidbody playerRigidbody;

    void Start()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        agent.speed = speed;

        player = FindAnyObjectByType<PlayerCollision>().transform;
    }

    void Update()
    {
        if (player != null)
        {
            agent.SetDestination(player.position);

            if (agent.velocity.magnitude > 0.1f)
            {
                anim.SetBool("isRunning", true); // Activa animación de correr
            }
            else
            {
                anim.SetBool("isRunning", false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("¡Jugador atrapado!");
            Destroy(other.gameObject); // Elimina al jugador SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            gameOverCanvas.gameObject.SetActive(true);
            playerRigidbody.linearVelocity = Vector3.zero;
            playerRigidbody.isKinematic = true;
            {
                gameOverCanvas.gameObject.SetActive(true);
            }
        }
    }
    /*public void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            gameOverCanvas.gameObject.SetActive(true);
            playerRigidbody.linearVelocity = Vector3.zero;
            playerRigidbody.isKinematic = true;
            {
                gameOverCanvas.gameObject.SetActive(true);
            }
        }
    }*/

}
