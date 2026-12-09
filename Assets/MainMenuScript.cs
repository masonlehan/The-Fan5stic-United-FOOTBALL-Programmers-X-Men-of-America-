
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;

public class MainMenuScript : MonoBehaviour
{
    public string firstLevelScene = "Level1";

    public Image startButtonImage;
    public Image quitButtonImage;

    public Outline startOutline;
    public Outline quitOutline;

    public Color normalColor = Color.white;
    public Color selectedColor = Color.green;

    public AudioSource sfxSource;
    public AudioClip menuMoveSound;
    public AudioClip menuSelectSound;

    [Range(0f, 1f)]
    public float soundEffectVolume = 1f;

    private int selectedOption = 0;
    private bool selectionInProgress = false;

    void Start()
    {
        Time.timeScale = 1f;
        UpdateMenu();
    }

    void Update()
    {
        HandleMenuInput();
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

            select = Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame;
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

        if (select && !selectionInProgress)
        {
            selectionInProgress = true;
            StartCoroutine(SelectMenuOption());
        }
    }

    IEnumerator SelectMenuOption()
    {
        PlaySFX(menuSelectSound);

        yield return new WaitForSecondsRealtime(0.25f);

        if (selectedOption == 0)
            StartGame();
        else
            QuitGame();
    }

    void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip, soundEffectVolume);
    }

    void UpdateMenu()
    {
        startButtonImage.color = selectedOption == 0 ? selectedColor : normalColor;

        quitButtonImage.color = selectedOption == 1 ? selectedColor : normalColor;

        startOutline.enabled = selectedOption == 0;
        quitOutline.enabled = selectedOption == 1;
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    
    public void QuitGame()
    {
        Application.Quit();
    
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}


