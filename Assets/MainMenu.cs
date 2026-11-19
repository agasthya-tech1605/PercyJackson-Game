using UnityEngine;
using UnityEngine.SceneManagement; // Required for loading scenes

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        // This loads the next scene in the build list (our Arena)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}