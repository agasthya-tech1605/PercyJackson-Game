using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameStateUI : MonoBehaviour
{
    public static GameStateUI Instance;

    [Header("Panel References")]
    public GameObject panel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI subtitleText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        if (panel != null) panel.SetActive(false);
    }

    public void ShowDefeat()
    {
        if (panel != null) panel.SetActive(true);
        if (titleText != null) titleText.text = "YOU DIED";
        if (subtitleText != null) subtitleText.text = "The arena claims another hero.";
        StopCameraShake();
        Time.timeScale = 0f;
    }

    public void ShowVictory()
    {
        if (panel != null) panel.SetActive(true);
        if (titleText != null) titleText.text = "VICTORY";
        if (subtitleText != null) subtitleText.text = "The Imp has been vanquished!";
        StopCameraShake();
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void StopCameraShake()
    {
        if (Camera.main != null)
        {
            CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
            if (cam != null) cam.StopShake();
        }
    }
}