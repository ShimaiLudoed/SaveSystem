using UnityEngine;
using System.IO;

public class JsonFileSaveSystem : ISaveSystem
{
  private readonly string saveDirectory;

  public JsonFileSaveSystem(string customPath = null)
  {
    if (!string.IsNullOrEmpty(customPath))
      saveDirectory = customPath;
    else
      saveDirectory = Path.Combine(Application.persistentDataPath, "Saves");
        
    if (!Directory.Exists(saveDirectory))
      Directory.CreateDirectory(saveDirectory);
  }

  private string GetFilePath(string key) => Path.Combine(saveDirectory, $"{key}.json");

  public void Save(string key, SaveData data)
  {
    string json = JsonUtility.ToJson(data, true);
    File.WriteAllText(GetFilePath(key), json);
    Debug.Log($"[JSON] Сохранено в {GetFilePath(key)}: {json}");
  }

  public SaveData Load(string key)
  {
    string filePath = GetFilePath(key);
    if (!File.Exists(filePath))
      return new SaveData();
        
    string json = File.ReadAllText(filePath);
    return JsonUtility.FromJson<SaveData>(json);
  }

  public bool HasSave(string key) => File.Exists(GetFilePath(key));

  public void Delete(string key)
  {
    string filePath = GetFilePath(key);
    if (File.Exists(filePath))
      File.Delete(filePath);
  }
}