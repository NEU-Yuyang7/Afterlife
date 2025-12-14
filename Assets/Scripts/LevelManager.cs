using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    [Header("Players")]
    public PlayerController whitePlayer;
    public PlayerController blackPlayer;

    [Header("Scene")]
    public string nextSceneName;

    [Header("Win SFX")]
    public AudioSource sfxSource;
    public AudioClip winClip;
    public float winDelay = 0.8f;

    public ScreenFader fader;
    public float restartFadeTime = 0.35f;

    private bool finished = false;

    void Awake()
    {
        if (!sfxSource)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
        }
    }

    void Start()
    {
        if (!fader) fader = FindFirstObjectByType<ScreenFader>();
        if (fader != null)
        {
            StartCoroutine(fader.FadeTo(0f, 0.35f));
        }
    }   

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            ReloadCurrentLevel();
            return;
        }

        if (finished) return;

        if (whitePlayer == null || blackPlayer == null) return;

        bool whiteOnGoal = IsPlayerOnOwnGoal(whitePlayer);
        bool blackOnGoal = IsPlayerOnOwnGoal(blackPlayer);

        if (whiteOnGoal && blackOnGoal)
        {
            finished = true;
            StartCoroutine(PlayWinAndLoad());
        }
    }

    void ReloadCurrentLevel()
    {
        if (finished) return;
        finished = true;
        StartCoroutine(ReloadWithFade());
    }

    IEnumerator ReloadWithFade()
    {
        if (fader != null)
            yield return fader.FadeTo(1f, restartFadeTime);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        yield return null;

        var newFader = FindFirstObjectByType<ScreenFader>();
        if (newFader != null)
        {
            yield return newFader.FadeTo(0f, restartFadeTime);
        }
    }

    bool IsPlayerOnOwnGoal(PlayerController p)
    {
        var g = p.GetCurrentGrid();
        Tile t = FindTileAt(g);
        if (t == null) return false;

        if (!t.IsGoal) return false;

        if (p.playerType == PlayerType.White)
            return t.baseColor == TileBaseColor.White;
        else
            return t.baseColor == TileBaseColor.Black;
    }

    Tile FindTileAt(Vector2Int g)
    {
        Vector3 world = Tile.GridToWorld(g, 0f);
        Collider[] hits = Physics.OverlapSphere(world + Vector3.up * 0.05f, 0.2f);
        foreach (var h in hits)
        {
            Tile t = h.GetComponent<Tile>();
            if (t != null) return t;
        }
        return null;
    }

    IEnumerator PlayWinAndLoad()
    {
        if (winClip) sfxSource.PlayOneShot(winClip);

        float wait = (winClip != null) ? Mathf.Max(winDelay, winClip.length) : winDelay;
        yield return new WaitForSeconds(wait);

        GoNextLevel();
    }

    void GoNextLevel()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
