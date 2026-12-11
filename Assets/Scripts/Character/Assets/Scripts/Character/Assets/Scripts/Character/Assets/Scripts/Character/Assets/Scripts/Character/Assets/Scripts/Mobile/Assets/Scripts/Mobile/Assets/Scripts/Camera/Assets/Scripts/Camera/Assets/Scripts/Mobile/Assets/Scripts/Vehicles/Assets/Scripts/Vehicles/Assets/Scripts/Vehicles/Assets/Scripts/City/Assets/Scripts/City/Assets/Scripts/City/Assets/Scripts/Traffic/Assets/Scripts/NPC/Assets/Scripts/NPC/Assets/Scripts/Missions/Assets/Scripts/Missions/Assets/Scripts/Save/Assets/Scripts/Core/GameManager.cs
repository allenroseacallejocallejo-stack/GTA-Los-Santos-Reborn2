
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Systems")]
    public PlayerData playerData;
    public SaveSystem saveSystem;
    public MissionSystem missionSystem;
    public CharacterSpawner characterSpawner;

    public bool gameStarted { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        StartGame();
    }

    public void StartGame()
    {
        if (gameStarted)
            return;

        gameStarted = true;

        if (saveSystem != null)
            saveSystem.LoadGame();

        Debug.Log("GTA: Los Santos Reborn started!");
        Debug.Log("Welcome, Allen Gab Thirdy!");
    }

    public void SaveProgress()
    {
        if (saveSystem != null)
            saveSystem.SaveGame();
    }

    public void QuitGame()
    {
        SaveProgress();
        Application.Quit();
    }
}
