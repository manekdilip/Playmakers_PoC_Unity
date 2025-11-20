using System;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Button startButton;

    [Space]
    public GameObject levelFailedPanel;
    public Button retryBtn;

    [Space]
    public GameObject levelCompletedPanel;
    public Button nextBtn;

    [Space]
    public GameObject confettiEffect;
    
    public static event Action OnGameStarted;
    private bool hasGameStarted;

    //Button events and player events
    private void OnEnable()
    {
        startButton.onClick.AddListener(StartGame);
        retryBtn.onClick.AddListener(ReloadScene);
        nextBtn.onClick.AddListener(ReloadScene);

        PlayerController.LevelCompleted += ShowLevelCompletedUI;
        PlayerController.LevelFailed += ShowLevelFailedUI;
    }

    private void OnDisable()
    {
        startButton.onClick.RemoveListener(StartGame);
        retryBtn.onClick.RemoveListener(ReloadScene);
        nextBtn.onClick.RemoveListener(ReloadScene);

        PlayerController.LevelCompleted -= ShowLevelCompletedUI;
        PlayerController.LevelFailed -= ShowLevelFailedUI;
    }

    // Start the game and hide start button
    void StartGame()
    {
        startButton.gameObject.SetActive(false);
        OnGameStarted?.Invoke();
    }

    private void Update()
    {
        //Start gameplay
        if (!hasGameStarted && Input.GetMouseButtonDown(0))
        {
            hasGameStarted = true;
            StartGame();
        }
    }

    //Level failed UI
    void ShowLevelFailedUI()
    {
        levelFailedPanel.SetActive(true);
    }

    //Level completed UI
    void ShowLevelCompletedUI()
    {
        confettiEffect.SetActive(true);
        levelCompletedPanel.SetActive(true);
    }

    //Reload current scene
    void ReloadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}
