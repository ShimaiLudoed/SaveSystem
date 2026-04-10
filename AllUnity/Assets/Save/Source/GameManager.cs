using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int basePoints = 10;
    [SerializeField] private SaveFormat saveFormat = SaveFormat.Json;
    
    public UnityEvent<int> OnScoreChanged;
    public UnityEvent<float> OnTimeChanged;

    private int currentScore;
    private float currentTime;
    private ISaveSystem saveSystem;
    private TimerService timerService;

    public enum SaveFormat { PlayerPrefs, Json }

    private void Awake()
    {
        InitializeSaveSystem();
        timerService = GetComponent<TimerService>();
        if (timerService == null)
            timerService = gameObject.AddComponent<TimerService>();
        
        LoadGame();
    }

    private void InitializeSaveSystem()
    {
        switch (saveFormat)
        {
            case SaveFormat.PlayerPrefs:
                saveSystem = new PlayerPrefsSaveSystem();
                Debug.Log("Используется PlayerPrefsSaveSystem");
                break;
            case SaveFormat.Json:
                saveSystem = new JsonFileSaveSystem();
                Debug.Log("Используется JsonFileSaveSystem");
                break;
        }
    }

    private void Start()
    {
        timerService.StartTimer();
        LoadGame();
    }

    private void Update()
    {
        currentTime = timerService.CurrentTime;
        OnTimeChanged?.Invoke(currentTime);
    }

    public void AddScore(float holdTime)
    {
        int pointsGained = Mathf.FloorToInt(basePoints * holdTime);
        currentScore += pointsGained;
        OnScoreChanged?.Invoke(currentScore);
        
        SaveGame();
    }

    public void SaveGame()
    {
        var saveData = new SaveData(currentScore, currentTime);
        saveSystem.Save("game_save", saveData);
    }

    public void LoadGame()
    {
        if (saveSystem.HasSave("game_save"))
        {
            var loadedData = saveSystem.Load("game_save");
            currentScore = loadedData.score;
            currentTime = loadedData.playTime;
            
            if (timerService != null)
                timerService.SetTime(currentTime);
            
            OnScoreChanged?.Invoke(currentScore);
            OnTimeChanged?.Invoke(currentTime);
        }
        else
        {
            currentScore = 0;
            currentTime = 0f;
        }
    }

    public void ResetGame()
    {
        currentScore = 0;
        timerService.ResetTimer();
        saveSystem.Delete("game_save");
        OnScoreChanged?.Invoke(0);
        OnTimeChanged?.Invoke(0);
    }

    public void SwitchSaveSystem()
    {
        SaveGame();
        InitializeSaveSystem();
        LoadGame();
    }
}