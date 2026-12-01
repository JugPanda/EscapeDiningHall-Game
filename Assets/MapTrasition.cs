using Unity.Cinemachine;
using UnityEngine;

public class MapTrasition : MonoBehaviour
{
    // PolygonCollider object to represent the boundary of each section of the game
    [SerializeField] PolygonCollider2D mapBoundary;

    // Camera object using the Cinemachine package
    CinemachineConfiner2D confiner;

    // Declare direction variable
    [SerializeField] Direction direction;

    // The additional value that will be added to the player's position to avoid running into the other map boundary
    [SerializeField] float additivePos = 2f;

    enum Direction { Up, Down, Left, Right }

    private void Awake()
    {
        confiner = FindAnyObjectByType<CinemachineConfiner2D>();
    }

    // Runs when there is a collision between the map boundary
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if there is a collision between the map boundary and the player
        if (collision.gameObject.CompareTag("Player")) {
            confiner.BoundingShape2D = mapBoundary;
            UpdatePlayerPosition(collision.gameObject);
        }
    }

    // Update the position of the player after the run into the map boundary transition point
    private void UpdatePlayerPosition(GameObject player)
    {
        Vector3 newPos = player.transform.position;

        // Check each case to determine which way the boundary is approached and add the necessary value to the player's position
        switch (direction)
        {
            case Direction.Up:
                newPos.y += additivePos;
                break;
            case Direction.Down:
                newPos.y -= additivePos;
                break;
            case Direction.Left:
                newPos.x += additivePos;
                break;
            case Direction.Right:
                newPos.x -= additivePos;
                break;
        }

        // Set the new position of the player
        player.transform.position = newPos;
    }
}
