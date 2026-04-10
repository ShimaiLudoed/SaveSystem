using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ClickButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
  [SerializeField] private GameManager gameManager;
  [SerializeField] private TMP_Text holdTimeText;
    
  private float holdStartTime;
  private bool isHolding;
  
  public void OnPointerDown(PointerEventData eventData)
  {
    holdStartTime = Time.time;
    isHolding = true;
        
    if (holdTimeText != null)
      holdTimeText.text = "Удерживай...";
    
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    if (!isHolding) return;
        
    float holdDuration = Time.time - holdStartTime;
    isHolding = false;
        
    gameManager.AddScore(holdDuration);
        
    if (holdTimeText != null)
      holdTimeText.text = $"Удержание: {holdDuration:F2} сек";
  }

  private void OnDisable()
  {
    isHolding = false;
  }
}