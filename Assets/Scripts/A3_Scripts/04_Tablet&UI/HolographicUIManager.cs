using UnityEngine;

public class HolographicUIManager : MonoBehaviour
{
    [Header("UI Pages")]
    public GameObject mainMenu;
    public GameObject shipStatusPanel;
    public GameObject crewHealthPanel;
    public GameObject entertainmentPanel;

    public void ShowShipStatus()
    {
        HideAll();
        shipStatusPanel.SetActive(true);
    }

    public void ShowCrewHealth()
    {
        HideAll();
        crewHealthPanel.SetActive(true);
    }

    public void ShowEntertainment()
    {
        HideAll();
        entertainmentPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        HideAll();
        mainMenu.SetActive(true);
    }

    private void HideAll()
    {
        mainMenu.SetActive(false);
        shipStatusPanel.SetActive(false);
        crewHealthPanel.SetActive(false);
        entertainmentPanel.SetActive(false);
    }
}