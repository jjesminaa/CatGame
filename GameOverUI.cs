using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    public Player player;
    public GameObject panel;
    public Button retryButton;
    public Button quitButton;
    public float showDelay = 1f;

    float timer;
    bool shown;

    void Start()
    {
        retryButton.onClick.AddListener(Retry);
        quitButton.onClick.AddListener(Quit);
    }

    void Update()
    {
        if (shown || !player.gameOver) return;

        timer += Time.deltaTime;
        if (timer >= showDelay)
        {
            shown = true;
            panel.SetActive(true);
        }
    }

    void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}