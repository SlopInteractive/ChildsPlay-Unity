
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance;

    [Header("References")]
    [SerializeField] private CanvasGroup fadeGroup;

    [Header("Settings")]
    [SerializeField] private float fadeDuration = 1f;

    private bool _isTransitioning = false;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Fade in when the game starts
        StartCoroutine(Fade(1f, 0f));
    }

    public void LoadScene(string sceneName)
    {
        if (!_isTransitioning)
            StartCoroutine(Transition(sceneName));
    }

    private IEnumerator Transition(string sceneName)
    {
        _isTransitioning = true;

        // Fade to black
        yield return StartCoroutine(Fade(0f, 1f));

        // Load scene
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
            yield return null;

        // Fade from black
        yield return StartCoroutine(Fade(1f, 0f));

        _isTransitioning = false;
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        fadeGroup.blocksRaycasts = true;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            fadeGroup.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        fadeGroup.alpha = endAlpha;
        fadeGroup.blocksRaycasts = endAlpha > 0f;
    }
}
