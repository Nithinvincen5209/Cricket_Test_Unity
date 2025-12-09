using UnityEngine;

public class PitchMarker : MonoBehaviour
{
    [Header("Movement Speed")]
    public float speed = 5f;

    [Header("Pitch Boundaries (Clamp)")]
    // Adjust these values in the Inspector to match your specific Pitch size
    public float xLimit = 1.5f;   // How far Left/Right (Width)
    public float zMin = 2.0f;     // Closest distance to bowler
    public float zMax = 18.0f;    // Furthest distance (near batsman)

    void Update()
    {
        MoveMarker();
    }

    void MoveMarker()
    {
        // 1. Get Input (Unity maps "Horizontal/Vertical" to WASD automatically)
        float moveX = Input.GetAxisRaw("Horizontal"); // A / D
        float moveZ = Input.GetAxisRaw("Vertical");   // W / S

        // 2. Calculate Direction
        // We use (moveX, 0, moveZ) because we are moving on flat ground
        Vector3 direction = new Vector3(moveX, 0, moveZ).normalized;

        // 3. Apply Movement
        // Space.World ensures that even if the marker is rotated, W always moves North
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        // 4. Clamp (Restrict) Position
        Vector3 currentPos = transform.position;

        // Clamp Left/Right (X Axis)
        currentPos.x = Mathf.Clamp(currentPos.x, -xLimit, xLimit);

        // Clamp Forward/Back (Z Axis)
        currentPos.z = Mathf.Clamp(currentPos.z, zMin, zMax);

        // Apply changes back to transform
        transform.position = currentPos;
    }
}