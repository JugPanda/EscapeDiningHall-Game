using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    // The speed of the enemy
    public float moveSpeed = 2f;

    // Rigid body of the enemy
    Rigidbody2D rb;

    // Target that the enemy will follow
    Transform target;

    // Declare the direction the enemy will move in
    Vector2 moveDirection;

    private void Awake()
    {
        // Get the 2D rigid body component and store into an variable
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Make the value of the target the position of an object with the "Player" tag
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        // Check if there is a target
        if (target)
        {
            // Change the direction the enemy will move based on the target's position
            Vector3 direction = (target.position - transform.position).normalized;
            moveDirection = direction;
        }
    }

    private void FixedUpdate()
    {
        // Check if there is a target
        if (target)
        {
            // Set the velocity of the rigid body equal to the direction multiplied by the speed
            rb.linearVelocity = new Vector2(moveDirection.x, moveDirection.y) * moveSpeed;
        }
    }
}
