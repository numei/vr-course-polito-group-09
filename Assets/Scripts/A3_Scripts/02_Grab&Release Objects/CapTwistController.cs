using UnityEngine;
using UnityEngine.InputSystem;

public class CapTwistController : MonoBehaviour
{
    [Header("Twist Settings")]
    public float openAngle = 90f;

    // 瓶盖本地旋转轴
    public Vector3 localTwistAxis = Vector3.forward;

    [Header("Right Hand")]
    // 拖入 Hierarchy 中的 XR Controller Right
    public Transform rightHandTransform;

    private Quaternion previousHandRotation;

    private float totalTwistAngle = 0f;

    private bool isTwisting = false;
    private bool isOpening = false;

    private void Update()
    {
        if (rightHandTransform == null || isOpening)
            return;

        // B 键按下：开始拧瓶盖
        if (Keyboard.current != null &&
            Keyboard.current.bKey.wasPressedThisFrame)
        {
            StartTwisting();
        }

        // B 键松开：停止拧瓶盖
        if (Keyboard.current != null &&
            Keyboard.current.bKey.wasReleasedThisFrame)
        {
            StopTwisting();
        }

        if (isTwisting)
        {
            UpdateTwist();
        }
    }

    private void StartTwisting()
    {
        isTwisting = true;

        previousHandRotation = rightHandTransform.rotation;

        totalTwistAngle = 0f;

        Debug.Log("Start twisting bottle cap.");
    }

    private void StopTwisting()
    {
        isTwisting = false;

        Debug.Log("Stop twisting bottle cap.");
    }

    private void UpdateTwist()
    {
        Quaternion currentRotation =
            rightHandTransform.rotation;

        Quaternion deltaRotation =
            currentRotation *
            Quaternion.Inverse(previousHandRotation);

        deltaRotation.ToAngleAxis(
            out float angle,
            out Vector3 axis
        );

        if (angle > 180f)
            angle -= 360f;

        Vector3 worldAxis =
            transform.TransformDirection(
                localTwistAxis.normalized
            );

        float signedAngle =
            angle * Vector3.Dot(axis, worldAxis);

        totalTwistAngle += signedAngle;

        previousHandRotation = currentRotation;

        // 瓶盖绕自身轴旋转
        transform.Rotate(
            localTwistAxis,
            signedAngle,
            Space.Self
        );

        if (Mathf.Abs(totalTwistAngle) >= openAngle)
        {
            OpenCap();
        }
    }

    private void OpenCap()
    {
        isOpening = true;
        isTwisting = false;

        Debug.Log("Bottle cap opened! 90 degrees reached.");
    }
}