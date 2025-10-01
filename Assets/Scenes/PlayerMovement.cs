using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;  // Speed of movement

    void Update()
    {
        // Get input from arrow keys or WASD
        float moveX = Input.GetAxis("Horizontal");  // A/D or Left/Right arrows
        float moveY = Input.GetAxis("Vertical");    // W/S or Up/Down arrows

        // Create movement vector
        Vector3 movement = new Vector3(moveX, moveY, 0f);

        // Apply movement
        transform.Translate(movement * moveSpeed * Time.deltaTime);
    }
}
