using System;

[Serializable]
public class SaveData
{
  public int score;
  public float playTime;
  public string lastSaveTime;

  public SaveData()
  {
    score = 0;
    playTime = 0f;
    lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
  }

  public SaveData(int score, float playTime)
  {
    this.score = score;
    this.playTime = playTime;
    lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
  }
}