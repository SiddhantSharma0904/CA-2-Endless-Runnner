using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public TextMeshProUGUI coinCounterText;
    public Image mutebuttonImage;
    public Sprite muteSprite;
    public Sprite unmuteSprite;
    public GameObject pauseMenu;
    public bool isMute = false;
    public bool isSettingClicked = false;

    private void Awake()
    {
        if (instance == true)
        {
            DestroyImmediate(gameObject);
            return;
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void OnPauseClicked()
    {
        GameManager.instance.isPaused = !GameManager.instance.isPaused;
        pauseMenu.SetActive(GameManager.instance.isPaused);

        if (GameManager.instance.isPaused)
            Time.timeScale = 0f;
        else
            Time.timeScale = 1f;
    }
    public void OnResumeClicked()
    {
        GameManager.instance.isPaused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }
    public void OnRestartClicked()
    {
        GameManager.instance.isPaused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;

        if (GameManager.instance != null)
            DestroyImmediate(GameManager.instance.gameObject);

        if (UIManager.instance != null)
            DestroyImmediate(UIManager.instance.gameObject);

        UnityEngine.SceneManagement.SceneManager.LoadScene("Gameplay");
    }
    public void OnQuitClicked()
    {
        GameManager.instance.isPaused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;

        if (GameManager.instance != null)
            DestroyImmediate(GameManager.instance.gameObject);

        if (UIManager.instance != null)
            DestroyImmediate(UIManager.instance.gameObject);

        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
    public void OnMuteButtonClicked()
    {
        if (isMute)
        {
            isMute = false;
            mutebuttonImage.sprite = unmuteSprite;
            AudioListener.volume = 1f;
        }
        else
        {
            isMute = true;
            mutebuttonImage.sprite = muteSprite;
            AudioListener.volume = 0f;
        }
    }
}