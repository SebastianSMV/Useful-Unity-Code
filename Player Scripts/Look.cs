using UnityEngine;
using UnityEngine.InputSystem;

public class lookScript : MonoBehaviour
{
    // External References //

    public GameObject head; // Head, which should be a child of the player in the tree

    // Public References //
    public bool CanLook;

    public float Sensitivity;

    // Private References //
    private InputAction lookInput;

    
    void Start()
    {
        CanLook = true;

        lookInput = InputSystem.actions.FindAction("Look");

        LockMouse();
    }


    void Update()
    {
        // Toggle if player can look //
        if (CanLook)
        {
            // Define the value of which the player is looking //
            Vector2 LookValue = lookInput.ReadValue<Vector2>();
            Vector3 rotationEuler = head.transform.eulerAngles;
            rotationEuler.x = NormalizeAngle(rotationEuler.x);

            // Rotate player's head //
            head.transform.Rotate(new Vector3(-(LookValue.y * Sensitivity ), LookValue.x * Sensitivity * (1 - Mathf.Abs(rotationEuler.x / 90)), 0));
            rotationEuler = head.transform.eulerAngles;
            rotationEuler.x = NormalizeAngle(rotationEuler.x);
            rotationEuler.x = Mathf.Clamp(rotationEuler.x, -85, 85);
            rotationEuler.z = 0;
            head.transform.eulerAngles = rotationEuler;
        }
    }

    public void LockMouse()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    public void UnlockMouse()
    {
        Cursor.lockState = CursorLockMode.None;
    }
    float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle > 180f) angle -= 360f;
        if (angle < -180f) angle += 360f;
        return angle;
    }
}
