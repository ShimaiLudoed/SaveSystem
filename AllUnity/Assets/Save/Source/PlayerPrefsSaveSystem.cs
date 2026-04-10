using UnityEngine;

public class PlayerPrefsSaveSystem : ISaveSystem
{
  private const string SCORE_KEY = "game_score";
  private const string TIME_KEY = "game_time";
  private const string LAST_SAVE_KEY = "last_save_time";

  public void Save(string key, SaveData data)
  {
    PlayerPrefs.SetInt($"{key}_score", data.score);
    PlayerPrefs.SetFloat($"{key}_time", data.playTime);
    PlayerPrefs.SetString($"{key}_lastSave", data.lastSaveTime);
    PlayerPrefs.Save();
    Debug.Log($"[PlayerPrefs] Сохранено: Score={data.score}, Time={data.playTime}");
  }

  public SaveData Load(string key)
  {
    var data = new SaveData();
    data.score = PlayerPrefs.GetInt($"{key}_score", 0);
    data.playTime = PlayerPrefs.GetFloat($"{key}_time", 0f);
    data.lastSaveTime = PlayerPrefs.GetString($"{key}_lastSave", "Нет сохранений");
    return data;
  }

  public bool HasSave(string key)
  {
    return PlayerPrefs.HasKey($"{key}_score");
  }

  public void Delete(string key)
  {
    PlayerPrefs.DeleteKey($"{key}_score");
    PlayerPrefs.DeleteKey($"{key}_time");
    PlayerPrefs.DeleteKey($"{key}_lastSave");
  }
}