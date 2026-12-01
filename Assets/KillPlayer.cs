using UnityEngine;
using UnityEngine.SceneManagement;

public class KillPlayer : MonoBehaviour
{
    // Scene number the game will load after the player dies
    public int Respawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Runs when enemy collides with the player
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the object the enemy runs into has the "Player" tag
        if (collision.gameObject.tag == "Player")
        {
            SceneManager.LoadScene(Respawn);
        }
    }
}
