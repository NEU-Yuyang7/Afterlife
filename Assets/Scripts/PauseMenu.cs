using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel;

    [Header("Scenes")]
    public string menuSceneName = "Main Menu";

    bool isOpen = false;

    void Start()
    {
        if (pausePanel) pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Toggle();
        }
    }

    public void Toggle()
    {
        if (isOpen) Close();
        else Open();
    }

    public void Open()
    {
        isOpen = true;
        if (pausePanel) pausePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Close()
    {
        isOpen = false;
        if (pausePanel) pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
