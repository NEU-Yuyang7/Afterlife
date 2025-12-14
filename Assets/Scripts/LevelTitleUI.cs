using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTitleUI : MonoBehaviour
{
    public string overrideTitle;
    TMP_Text text;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
        Refresh();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene s, LoadSceneMode mode)
    {
        Refresh();
    }

    void Refresh()
    {
        if (!text) return;
        text.text = string.IsNullOrEmpty(overrideTitle)
            ? SceneManager.GetActiveScene().name
            : overrideTitle;
    }
}
