using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class BottleGrabStateManager : MonoBehaviour
{
    [Header("Grab Interactables")]
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable bodyGrab;
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable capGrab;

    private void Awake()
    {
        // 初始状态：瓶身可以抓，瓶盖不能抓
        capGrab.enabled = false;
    }

    private void OnEnable()
    {
        bodyGrab.selectEntered.AddListener(OnBodyGrabbed);
        bodyGrab.selectExited.AddListener(OnBodyReleased);
    }

    private void OnDisable()
    {
        bodyGrab.selectEntered.RemoveListener(OnBodyGrabbed);
        bodyGrab.selectExited.RemoveListener(OnBodyReleased);
    }

    private void OnBodyGrabbed(SelectEnterEventArgs args)
    {
        // 瓶身被抓住后，激活瓶盖交互
        capGrab.enabled = true;

        Debug.Log("Bottle grabbed: Cap interaction enabled.");
    }

    private void OnBodyReleased(SelectExitEventArgs args)
    {
        // 瓶身释放后，关闭瓶盖交互
        capGrab.enabled = false;

        Debug.Log("Bottle released: Cap interaction disabled.");
    }
}