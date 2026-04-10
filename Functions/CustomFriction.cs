// Functions to create custom friction, eg. to only apply friction while the player is not moving.

float GetFriction()
{
    Ray ray = new Ray(player.transform.position, Vector3.down);
    bool hit = Physics.Raycast(ray);
    if (hit)
    {
        return Physics.RaycastAll(ray)[0].collider.GetComponent<Friction>().GetFriction(); // Gets the "Friction" Script attached to the ground. The "GetFriction" Function returns a number which is the friction.
    }
    else {return 0;}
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
//  Usage Example:
//  rigidbody.linearVelocity = new Vector3(
//  x: VelocityAfterFriction(GetFriction(), rigidbody.linearVelocity.x, rigidbody.linearVelocity.z),
//  y: rigidbody.linearVelocity.y,
//  z: VelocityAfterFriction(GetFriction(), rigidbody.linearVelocity.z, rigidbody.linearVelocity.x)
//  );