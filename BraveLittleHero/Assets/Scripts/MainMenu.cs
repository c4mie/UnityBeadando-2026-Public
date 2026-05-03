using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("House");
    }

    public void QuitGame()
    {
        Debug.Log("Kattintottál a kilépésre!");

        Application.Quit();
    }
}