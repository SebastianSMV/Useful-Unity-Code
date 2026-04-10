// REMEMBER TO ADJUST THE COLLIDER THAT THE FUNCTION USES // // addition is recommended to be set to 0.1f //

bool IsGrounded(GameObject gameObject, float addition)
{
    Ray ray = new Ray(gameObject.transform.position, Vector3.down);
    return Physics.Raycast(ray, (gameObject.GetComponent<collider>().height / 2) + addition);
}