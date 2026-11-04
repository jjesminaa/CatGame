using System.Collections;
using UnityEngine;
using TMPro;

public class StartPrompt : MonoBehaviour
{
    public TextMeshProUGUI promptText;
    public Player player;
    public GameObject house;
    public AudioSource audioSource;
    public AudioClip breakSound;
    public AudioClip wooshSound;

    public float fadeSpeed = 1.5f;
    public float minAlpha = 0.1f;
    public float maxAlpha = 1f;
    public float startDelay = 3f;

    public float breakVolume = 1f;
    public float wooshVolume = 1f;

    bool started;

    void Start()
    {
        Time.timeScale = 0f;
    }

    void Update()
    {
        if (started) return;

        float t = (Mathf.Sin(Time.unscaledTime * fadeSpeed) + 1f) / 2f;
        Color c = promptText.color;
        c.a = Mathf.Lerp(minAlpha, maxAlpha, t);
        promptText.color = c;

        if (Input.GetMouseButtonDown(0))
        {
            started = true;
            promptText.gameObject.SetActive(false);
            StartCoroutine(BeginRun());
        }
    }

    IEnumerator BeginRun()
    {
        yield return new WaitForSecondsRealtime(startDelay);

        Time.timeScale = 1f;
        player.Launch();

        audioSource.PlayOneShot(breakSound, breakVolume);
        audioSource.PlayOneShot(wooshSound, wooshVolume);


        yield return new WaitForSecondsRealtime(2);
        Destroy(house);
    }
}