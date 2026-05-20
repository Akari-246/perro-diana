using UnityEngine;
using UnityEngine.SceneManagement;

public class muerte : MonoBehaviour
{
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
            RestartScene();
        }
    }
    public void RestartScene()
    {
        string currentSceneName = SceneManager.GetActiveScene().name; //obtiene el nombre, accede a la escena

        SceneManager.LoadScene(currentSceneName); //se llama a la escena y la reinicia
    }
}
