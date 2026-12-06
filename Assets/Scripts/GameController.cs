using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController gameController;

    public PlayerRB player;
    public UIController uiController;

    public bool isPlaying;
    public bool isPaused;
    public bool isTutorialCompleted;

    /*[HideInInspector]*/
    public Vector3 lastSave;

    [Header("Game Phase")]
    public bool isInJumpMinigame;
    public bool shouldCameraFollow;

    [Header("Items")]
    public bool hasPickaxe; //Deixei a nomenclatura genérica, mas seria a picareta inicialmente

    private void Awake()
    {
        if (gameController == null)
        {
            gameController = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void BeginGame()
    {
        isPlaying = true;
        AnalyticsTest.Instance.AddAnalytics("Game", "Start", System.DateTime.Now.ToString("d/M/y HH:mm"));
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        isPaused = true;
    }
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void BeginJumpMinigame()
    {
        player.jumpHeight *= 1.5f;
        player.isInJumpMinigame = true;
        shouldCameraFollow = true;
    }

    public void EndJumpMinigame()
    {
        player.jumpHeight /= 1.5f;
        player.isInJumpMinigame = false;
        shouldCameraFollow = false;
    }

    public void SaveGame(Vector3 Save)
    {
        lastSave = Save;
    }

    public void CloseGame()
    {
        Debug.Log("Fechei o jogo");
        AnalyticsTest.Instance.AddAnalytics("Game", "Close", "1");
        AnalyticsTest.Instance.Save();
        Application.Quit();

    }

}
