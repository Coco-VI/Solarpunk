using UnityEngine;
using UnityEngine.InputSystem;

public class DroneMovement : MonoBehaviour
{
    public float speed = 5f;
    public float verticalSpeed = 3f;

    void Update()
    {
        Vector3 direction = Vector3.zero;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

     
        if (keyboard.wKey.isPressed) // Z
            direction += Vector3.forward;

        if (keyboard.sKey.isPressed) // S
            direction += Vector3.back;

        if (keyboard.aKey.isPressed) // Q
            direction += Vector3.left;

        if (keyboard.dKey.isPressed) // D
            direction += Vector3.right;

        transform.Translate(direction.normalized * speed * Time.deltaTime, Space.World);
    }
}
