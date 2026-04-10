using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManagerSave : MonoBehaviour
{
  [SerializeField] private TMP_Text scoreText;
  [SerializeField] private TMP_Text timeText;
  [SerializeField] private GameManager gameManager;
  [SerializeField] private Button resetButton;
  [SerializeField] private Button switchSaveButton;

  private void Start()
  {
    gameManager.OnScoreChanged.AddListener(UpdateScoreUI);
    gameManager.OnTimeChanged.AddListener(UpdateTimeUI);
        
    if (resetButton != null)
      resetButton.onClick.AddListener(() => gameManager.ResetGame());
        
    if (switchSaveButton != null)
      switchSaveButton.onClick.AddListener(() => gameManager.SwitchSaveSystem());
    
    UpdateScoreUI(gameManager.OnScoreChanged != null ? 0 : 0);
  }

  private void UpdateScoreUI(int score)
  {
    if (scoreText != null)
      scoreText.text = $"Очки: {score}";
  }

  private void UpdateTimeUI(float time)
  {
    if (timeText != null)
    {
      System.TimeSpan t = System.TimeSpan.FromSeconds(time);
      timeText.text = $"Время игры: {t:mm\\:ss\\.ff}";
    }
  }

  private void OnDestroy()
  {
    if (gameManager != null)
    {
      gameManager.OnScoreChanged.RemoveListener(UpdateScoreUI);
      gameManager.OnTimeChanged.RemoveListener(UpdateTimeUI);
    }
  }
}