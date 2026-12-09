using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LevelTimer : MonoBehaviour
{
    public float timeRemaining = 60f;

    public Rigidbody2D playerRb;

    public TMP_Text timerText;
    public TMP_Text countdownText;
    public GameObject timesUpPanel;
    public GameObject levelCompletePanel;

    public Image restartButtonImage;
    public Image quitButtonImage;
    public Image nextLevelButtonImage;
    public Image winQuitButtonImage;

    public Outline restartOutline;
    public Outline quitOutline;
    public Outline nextLevelOutline;
    public Outline winQuitOutline;

    public Color restartColor = new Color(0f, 0.6f, 0f);
    public Color restartSelectedColor = new Color(0.5f, 1f, 0.5f);

    public Color quitColor = Color.red;
    public Color quitSelectedColor = new Color(1f, 0.5f, 0.5f);

    public AudioSource audioSource;
    public AudioSource sfxSource;

    public AudioClip levelMusic;
    public AudioClip countdownMusic;
    public AudioClip gameOverMusic;

    public AudioClip countdownTickSound;
    public AudioClip countdownGoSound;
    public AudioClip gameOverSound;
    public AudioClip levelCompleteSound;
    public AudioClip menuMoveSound;
    public AudioClip menuSelectSound;

    [Range(0f, 1f)]
    public float levelMusicVolume = 0.5f;

    [Range(0f, 1f)]
    public float countdownMusicVolume = 0.25f;

    [Range(0f, 1f)]
    public float gameOverMusicVolume = 0.5f;

    [Range(0f, 1f)]
    public float soundEffectVolume = 1f;

    private bool timerRunning = false;
    private bool countdownActive = true;
    private bool countdownMusicPlaying = false;
    private bool levelWon = false;
    private int selectedOption = 0;

    void Start()
    {
        Time.timeScale = 1f;

        timesUpPanel.SetActive(false);
        levelCompletePanel.SetActive(false);

        if (countdownText != null)
            countdownText.gameObject.SetActive(true);

        UpdateTimerDisplay();

        if (audioSource != null && levelMusic != null)
        {
            audioSource.clip = levelMusic;
            audioSource.volume = levelMusicVolume;
            audioSource.loop = true;
            audioSource.Play();
        }

        StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.simulated = false;
        }
        
        countdownText.gameObject.SetActive(true);
        for (int i = 3; i > 0; i--)
        {
            countdownText.text = i.ToString();
            PlaySFX(countdownTickSound);
            yield return new WaitForSecondsRealtime(1f);
        }
        countdownText.text = "GO!";
        PlaySFX(countdownGoSound);
        
        yield return new WaitForSecondsRealtime(0.5f);
        
        countdownText.gameObject.SetActive(false);

        if (playerRb != null) playerRb.simulated = true;
        countdownActive = false;
        timerRunning = true;
    }

    void Update()
    {
        if (timerRunning)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 20f && !countdownMusicPlaying)
            {
                countdownMusicPlaying = true;

                if (audioSource != null && countdownMusic != null)
                {
                    audioSource.Stop();
                    audioSource.clip = countdownMusic;
                    audioSource.volume = countdownMusicVolume;
                    audioSource.loop = true;
                    audioSource.Play();
                }
            }

            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                timerRunning = false;

                timesUpPanel.SetActive(true);

                PlaySFX(gameOverSound);

                if (audioSource != null)
                {
                    audioSource.Stop();

                    if (gameOverMusic != null)
                    {
                        audioSource.clip = gameOverMusic;
                        audioSource.volume = gameOverMusicVolume;
                        audioSource.loop = false;
                        audioSource.Play();
                    }
                }

                Time.timeScale = 0f;
                UpdateMenu();
            }

            UpdateTimerDisplay();
        }
        else if (!countdownActive)
        {
            HandleMenuInput();
        }
    }

    public void LevelComplete()
    {
        if (!timerRunning)
            return;

        timerRunning = false;
        levelWon = true;
        selectedOption = 0;

        levelCompletePanel.SetActive(true);

        PlaySFX(levelCompleteSound);

        if (audioSource != null)
            audioSource.Stop();

        Time.timeScale = 0f;

        UpdateMenu();
    }

    void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, soundEffectVolume);
        }
    }

    void UpdateTimerDisplay()
    {
        timerText.text = "Time: " + Mathf.CeilToInt(timeRemaining);
    }

    
    void HandleMenuInput()
    {
        bool moveUp = false;
        bool moveDown = false;
        bool select = false;

        if (Keyboard.current != null)
        {
            moveUp = Keyboard.current.upArrowKey.wasPressedThisFrame;
            moveDown = Keyboard.current.downArrowKey.wasPressedThisFrame;

            select = Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame;
        }

        if (Gamepad.current != null)
        {
            moveUp |= Gamepad.current.dpad.up.wasPressedThisFrame || Gamepad.current.leftStick.up.wasPressedThisFrame;

            moveDown |= Gamepad.current.dpad.down.wasPressedThisFrame || Gamepad.current.leftStick.down.wasPressedThisFrame;

        select |= Gamepad.current.buttonSouth.wasPressedThisFrame || Gamepad.current.startButton.wasPressedThisFrame;
        }

        if (moveUp || moveDown)
        {
            selectedOption = 1 - selectedOption;
            PlaySFX(menuMoveSound);
            UpdateMenu();
        }

        if (select)
        {
            StartCoroutine(SelectMenuOption());
        }
    }

    IEnumerator SelectMenuOption()
    {
        PlaySFX(menuSelectSound);

        yield return new WaitForSecondsRealtime(0.25f);

        if (levelWon)
        {
            if (selectedOption == 0) GoToNextLevel();
            
            else
            QuitGame();
        }
            
        else
        {
            if (selectedOption == 0)
            RestartLevel();
                
            else
            QuitGame();
            }
        }


    void UpdateMenu()
    {
        if (levelWon)
        {
            nextLevelButtonImage.color = selectedOption == 0 ? restartSelectedColor : restartColor;

            winQuitButtonImage.color = selectedOption == 1 ? quitSelectedColor : quitColor;

            nextLevelOutline.enabled = selectedOption == 0;
            winQuitOutline.enabled = selectedOption == 1;
        }
        else
        {
            restartButtonImage.color = selectedOption == 0 ? restartSelectedColor : restartColor;

            quitButtonImage.color = selectedOption == 1 ? quitSelectedColor : quitColor;

            restartOutline.enabled = selectedOption == 0;
            quitOutline.enabled = selectedOption == 1;
        }
    }

    public void GoToNextLevel()
    {
        Time.timeScale = 1f;
        SceneController.instance.NextLevel();
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }
}
