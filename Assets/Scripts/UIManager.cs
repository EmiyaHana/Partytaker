using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD (Steps & Level)")]
    public TextMeshProUGUI stepsText;
    public TextMeshProUGUI levelText;
    public string levelDisplayName = "Level 1";

    [Header("Option / Audio Settings")]
    public GameObject optionPanel;
    public Slider volumeSlider;
    public string mainMenuSceneName = "MainMenu";

    [Header("Game Over UI")]
    public GameObject gameOverPanel;

    [Header("Victory UI (Final Level)")]
    public GameObject victoryPanel;
    public CanvasGroup blackFadeCanvasGroup;
    public float fadeDuration = 5f;
    public float victoryDisplayTime = 15f;

    private bool isFinalSequenceRunning = false;
    private int gameOverOpenFrame = -1;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (levelText != null) levelText.text = levelDisplayName;
        if (optionPanel != null) optionPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);

        if (blackFadeCanvasGroup != null)
        {
            blackFadeCanvasGroup.alpha = 0f;
            blackFadeCanvasGroup.gameObject.SetActive(false);
        }

        if (volumeSlider != null)
        {
            float savedVol = PlayerPrefs.GetFloat("MasterVolume", 1f);
            AudioListener.volume = savedVol;
            volumeSlider.value = savedVol;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    private void Update()
    {
        if (stepsText != null && GameManager.Instance != null)
        {
            stepsText.text = $"{GameManager.Instance.currentTurns}";
        }

        if (GameManager.Instance != null && GameManager.Instance.currentTurns <= 0 
            && !DialogueManager.Instance.isDialogueActive && !GameManager.Instance.isGameOver)
        {
            ShowGameOverPanel();
        }

        if (gameOverPanel != null && gameOverPanel.activeSelf && Time.frameCount > gameOverOpenFrame)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
            {
                OnRetryButtonClicked();
            }
        }
    }

    public void ToggleOptionPanel()
    {
        if (optionPanel == null) return;
        bool nextState = !optionPanel.activeSelf;
        optionPanel.SetActive(nextState);
        GameManager.Instance.isSoftLocked = nextState;
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void ShowGameOverPanel()
    {
        GameManager.Instance.TriggerGameOver();
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            gameOverOpenFrame = Time.frameCount;
        }
    }

    public void OnRetryButtonClicked()
    {
        /*string currentScene = SceneManager.GetActiveScene().name;
        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.LoadSceneWithCurtain(currentScene);
        else
            GameManager.Instance.RestartLevel();*/

        if (GameManager.Instance != null)
            GameManager.Instance.RestartLevel();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void StartFinalVictorySequence()
    {
        if (isFinalSequenceRunning) return;
        StartCoroutine(FinalVictoryRoutine());
    }

    private IEnumerator FinalVictoryRoutine()
    {
        isFinalSequenceRunning = true;
        GameManager.Instance.isSoftLocked = true;

        if (blackFadeCanvasGroup != null)
        {
            blackFadeCanvasGroup.gameObject.SetActive(true);
            yield return StartCoroutine(FadeCanvasGroup(blackFadeCanvasGroup, 0f, 1f, fadeDuration));
        }

        if (victoryPanel != null) victoryPanel.SetActive(true);
        if (blackFadeCanvasGroup != null)
        {
            yield return StartCoroutine(FadeCanvasGroup(blackFadeCanvasGroup, 1f, 0f, 2f));
        }

        yield return new WaitForSeconds(victoryDisplayTime);

        if (blackFadeCanvasGroup != null)
        {
            yield return StartCoroutine(FadeCanvasGroup(blackFadeCanvasGroup, 0f, 1f, fadeDuration));
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup cg, float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;
        cg.alpha = startAlpha;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            yield return null;
        }
        cg.alpha = endAlpha;
    }

    public void OnMainMenuButtonClicked()
    {
        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.LoadSceneWithCurtain(mainMenuSceneName);
        else
            SceneManager.LoadScene(mainMenuSceneName);
    }
}