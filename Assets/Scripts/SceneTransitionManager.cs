using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [Header("Loading Curtain UI")]
    public RectTransform curtainPanel;
    public TextMeshProUGUI loadingText;

    [Header("Timing Settings")]
    public float slideDuration = 1.0f;
    public float minHoldDuration = 3.5f;

    private bool isTransitioning = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (curtainPanel != null)
        {
            float screenHeight = Screen.height > 0 ? Screen.height : 1080f;
            curtainPanel.anchoredPosition = new Vector2(0, screenHeight);
            curtainPanel.gameObject.SetActive(false);
        }
    }

    public void LoadSceneWithCurtain(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(TransitionRoutine(sceneName));
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        isTransitioning = true;
        float screenHeight = curtainPanel.rect.height > 0 ? curtainPanel.rect.height : 1080f;

        curtainPanel.gameObject.SetActive(true);
        if (loadingText != null) loadingText.text = "LOADING...";

        yield return StartCoroutine(SlideCurtain(new Vector2(0, screenHeight), Vector2.zero, slideDuration));

        float loadTimer = 0f;
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        while (!asyncLoad.isDone)
        {
            loadTimer += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            if (loadingText != null)
                loadingText.text = $"LOADING... {Mathf.RoundToInt(progress * 100)}%";

            if (asyncLoad.progress >= 0.9f && loadTimer >= minHoldDuration)
            {
                asyncLoad.allowSceneActivation = true;
            }
            yield return null;
        }

        yield return null;

        yield return StartCoroutine(SlideCurtain(Vector2.zero, new Vector2(0, screenHeight), slideDuration));

        curtainPanel.gameObject.SetActive(false);
        isTransitioning = false;
    }

    private IEnumerator SlideCurtain(Vector2 startPos, Vector2 endPos, float duration)
    {
        float elapsed = 0f;
        curtainPanel.anchoredPosition = startPos;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            curtainPanel.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }
        curtainPanel.anchoredPosition = endPos;
    }
}