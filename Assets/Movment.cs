using UnityEngine;

public class Movment : MonoBehaviour
{
    public float moveSpeed = 5f; // Adjust this in the Inspector

    void Update()
    {
        // Get input for horizontal (A/D) and vertical (W/S)
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        // Movement relative to the cannon's facing direction
        Vector3 movement = transform.right * horizontalInput + transform.forward * verticalInput;

        // Apply movement
        transform.position += movement * moveSpeed * Time.deltaTime;
    }
}