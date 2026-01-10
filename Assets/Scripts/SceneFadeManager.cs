using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneFadeManager : MonoBehaviour
{
    public static SceneFadeManager Instance;

    public float fadeDuration = 1f;

    private CanvasGroup canvasGroup;
    private bool isFading;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(transform.root.gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(transform.root.gameObject);

        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(FadeIn());
    }

    public void LoadScene(int buildIndex)
    {
        if (!isFading)
            StartCoroutine(FadeOutAndLoad(buildIndex));
    }

    IEnumerator FadeIn()
    {
        isFading = true;

        float timer = fadeDuration;
        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            canvasGroup.alpha = timer / fadeDuration;
            yield return null;
        }

        canvasGroup.alpha = 0f;
        isFading = false;
    }

    IEnumerator FadeOutAndLoad(int buildIndex)
    {
        isFading = true;

        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = timer / fadeDuration;
            yield return null;
        }

        canvasGroup.alpha = 1f;

        SceneManager.LoadScene(buildIndex);
    }
}
