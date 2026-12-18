using UnityEngine;

[DisallowMultipleComponent]
public sealed class AirlockDoorCollision : MonoBehaviour
{
    void Awake()
    {
        // Local dimensions of Airlock_Door 1. The imported GLB stays untouched.
        Transform left = transform.Find("Door_Left");
        Transform right = transform.Find("Door_Right");
        Transform bottom = transform.Find("Door_Bottom");
        if (!left || !right || !bottom)
        {
            Debug.LogError("Airlock door panels missing. Check the imported hierarchy.", this);
            return;
        }

        // Leave the keypad clear on the front face of the frame.
        AddBox(transform, new Vector3(-1.25f, 1.8f, 0), new Vector3(0.9f, 3.6f, 0.32f));
        AddBox(transform, new Vector3( 1.25f, 1.8f, 0), new Vector3(0.9f, 3.6f, 0.32f));
        AddBox(transform, new Vector3(0, 3.17f, 0), new Vector3(1.6f, 0.86f, 0.32f));

        // Attach to the animated transforms so opening and closing move the blockers.
        Vector3 size = new Vector3(1.43f, 1.84f, 0.16f);
        AddBox(left, Vector3.zero, size);
        AddBox(right, Vector3.zero, size);

        // At open Y = -0.2 the top is 0.076 m above the floor at scene scale.
        AddBox(bottom, new Vector3(0, -0.2f, 0), new Vector3(2.12f, 1f, 0.16f));
    }

    static void AddBox(Transform owner, Vector3 center, Vector3 size)
    {
        var box = owner.gameObject.AddComponent<BoxCollider>();
        box.center = center;
        box.size = size;
        box.isTrigger = false;
    }
}
