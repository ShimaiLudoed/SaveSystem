using UnityEngine;

public class TimerService : MonoBehaviour
{
  private float startTime;
  private float pausedTime;
  private bool isRunning;

  public float CurrentTime 
  { 
    get 
    {
      if (!isRunning) return pausedTime;
      return Time.time - startTime;
    }
  }

  public void StartTimer()
  {
    startTime = Time.time - (isRunning ? pausedTime : 0);
    isRunning = true;
  }

  public void PauseTimer()
  {
    if (isRunning)
    {
      pausedTime = CurrentTime;
      isRunning = false;
    }
  }

  public void ResumeTimer()
  {
    if (!isRunning)
    {
      startTime = Time.time - pausedTime;
      isRunning = true;
    }
  }

  public void ResetTimer()
  {
    isRunning = false;
    pausedTime = 0f;
    startTime = 0f;
  }

  public void SetTime(float time)
  {
    if (isRunning)
    {
      startTime = Time.time - time;
    }
    else
    {
      pausedTime = time;
    }
  }
}