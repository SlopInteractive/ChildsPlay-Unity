
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance;

    [Header("References")]
    [SerializeField] private Animator _animator;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // DontDestroyOnLoad(gameObject);
    }

    public void TransitionToScene(string sceneName)
    {
        StartCoroutine(LoadScene(sceneName));
    }
    
    public IEnumerator LoadScene(string sceneName)
    {
        _animator.SetTrigger("Start");

        yield return new WaitForSeconds(0.2f);

        SceneManager.LoadScene(sceneName);
    }
}
