using UnityEngine;
using UnityEngine.SceneManagement;

public class menuFinal : MonoBehaviour
{
    public void Play()
    {
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        SceneManager.LoadScene("NivelUno");
    }

    public void Quit()
    {
        Application.Quit(); 

    }
}
