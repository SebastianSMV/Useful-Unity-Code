using UnityEngine;
using UnityEngine.InputSystem;

public class moveScript : MonoBehaviour
{
    // External References //
    public GameObject player; // Player in the tree
    public GameObject head; // Head should be a child of the player in the tree

    // Public References //
    public bool canMove;
    public bool frictionToggle;
    public bool canJump;

    public float strafeSpeed;
    public float forwardSpeed;
    public float reverseSpeed;
    public float maxSpeed;

    public float jumpHeight;

    // Private References //
    private InputAction moveInput;
    private InputAction jumpInput;

    private new Rigidbody rigidbody;

    private bool applyFriction;
    void Start()
    {
        rigidbody = player.GetComponent<Rigidbody>();
        
        rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
        
        moveInput = InputSystem.actions.FindAction("Move");
        jumpInput = InputSystem.actions.FindAction("Jump");
    }

    void Update()
    {

        // Check which way player is facing //
        float rotationalMultiplierX = (Mathf.Abs(NormalizeAngle(head.transform.eulerAngles.y + 90) / 180) - 0.5f) * 2;
        float rotationalMultiplierZ = -((Mathf.Abs(NormalizeAngle(head.transform.eulerAngles.y) / 180) - 0.5f) * 2);

        // Movement Control //
        if (canMove)
        {
            Vector2 moveValue = moveInput.ReadValue<Vector2>();

            if (moveValue != Vector2.zero)
            {
                applyFriction = false;
            }
            else
            {
                applyFriction = true;
            }

            // Get how much should get added to the strafing velocity //
            float xStrafeVector = moveValue.x * rotationalMultiplierZ * strafeSpeed;
            float zStrafeVector = moveValue.x * -rotationalMultiplierX * strafeSpeed;

            // Get how much should get added to forward and backwards velocity //
            float xFRVector;
            if (moveValue.y < 0) {xFRVector = moveValue.y * rotationalMultiplierX * reverseSpeed;}
            else {xFRVector = moveValue.y * rotationalMultiplierX * forwardSpeed;}
                
            float zFRVector;
            if (moveValue.y < 0) {zFRVector = moveValue.y * rotationalMultiplierZ * reverseSpeed;}
            else {zFRVector = moveValue.y * rotationalMultiplierZ * forwardSpeed;}

            // Make the player unable to accelerate past the max speed //
            float xVector = xStrafeVector + xFRVector;
            float zVector = zStrafeVector + zFRVector;

            //print(Mathf.Abs(rigidbody.linearVelocity.x) + Mathf.Abs(rigidbody.linearVelocity.z)); //  ------ Prints players velocity ------ //
            
            // Add force //
            rigidbody.AddForce(new Vector3(xVector, 0, zVector));

            // Adjust speed if player has exceded the maximum speed //
            if (Mathf.Abs(rigidbody.linearVelocity.x) + Mathf.Abs(rigidbody.linearVelocity.z) > maxSpeed)
            {
                float velocityX = rigidbody.linearVelocity.x;
                float velocityZ = rigidbody.linearVelocity.z;

                float xFactor = velocityX / maxSpeed;
                float zFactor = velocityZ / maxSpeed;
                float overflow = Mathf.Abs(velocityX) + Mathf.Abs(velocityZ) - maxSpeed;
                rigidbody.linearVelocity = new Vector3(velocityX - overflow * xFactor, rigidbody.linearVelocity.y, velocityZ - overflow * zFactor);
            }
        }

        // Apply Friction //
        if (applyFriction && frictionToggle && IsGrounded())
        {
            rigidbody.linearVelocity = new Vector3(
                VelocityAfterFriction(GetFriction(), rigidbody.linearVelocity.x, rigidbody.linearVelocity.z),
                rigidbody.linearVelocity.y,
                VelocityAfterFriction(GetFriction(), rigidbody.linearVelocity.z, rigidbody.linearVelocity.x)
                );
        }

        // Jump Control //
        if (canJump && jumpInput.WasPressedThisFrame() && IsGrounded())
        {
            rigidbody.AddForce(Vector3.up * jumpHeight);
        }
    }
    bool IsGrounded()
    {
        Ray ray = new Ray(player.transform.position, Vector3.down);
        return Physics.Raycast(ray, (player.GetComponent<CapsuleCollider>().height / 2) + 0.1f);
    }
    float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle > 180f) angle -= 360f;
        if (angle < -180f) angle += 360f;
        return angle;
    }
    float VelocityAfterFriction(float friction, float velocity, float velocityB)
    {
        friction *= Mathf.Abs(velocity) / (Mathf.Abs(velocity) + Mathf.Abs(velocityB));

        // Adds or decreases velocity with friction //
        if (Mathf.Abs(velocity) < friction){return 0;}
        if (velocity > 0){return velocity - friction;}
        else if (velocity < 0){return velocity + friction;}
        else {return 0;}
    }
    float GetFriction()
    {
        Ray ray = new Ray(player.transform.position, Vector3.down);
        bool hit = Physics.Raycast(ray);
        if (hit)
        {
            return Physics.RaycastAll(ray)[0].collider.GetComponent<Friction>().GetFriction();
        }
        else {return 0;}
    }
}
