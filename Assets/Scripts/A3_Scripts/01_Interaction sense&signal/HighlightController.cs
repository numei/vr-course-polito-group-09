
using UnityEngine;

public class HighlightController : MonoBehaviour
{
    [Header("Highlight Settings")]
    public HighlightEffect highlightEffect;

    private int nearbyHands = 0;

    public void EnterRange()
    {
        nearbyHands++;
        UpdateHighlight();
    }

    public void ExitRange()
    {
        nearbyHands = Mathf.Max(0, nearbyHands - 1);
        UpdateHighlight();
    }

    private void UpdateHighlight()
    {
        if (highlightEffect != null)
        {
            highlightEffect.SetHighlight(nearbyHands > 0);
        }
    }
}