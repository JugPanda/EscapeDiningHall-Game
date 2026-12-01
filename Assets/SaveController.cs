using System.IO;
using Unity.Cinemachine;
using UnityEngine;

public class SaveController : MonoBehaviour
{
    // Location of where the data is being saved
    private string saveLocation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Define the save location
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");

        // Load the game from the save location
        LoadGame();
    }

    // Save player data into a JSON file
    public void SaveGame()
    {
        // Store the player position data into an object
        SaveData saveData = new SaveData
        {
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            mapBoundary = FindAnyObjectByType<CinemachineConfiner2D>().BoundingShape2D.gameObject.name
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
    }

    // Load player data from a JSON file
    public void LoadGame()
    {
        // Check if there is a local JSON file that exists
        if (File.Exists(saveLocation))
        {
            // Load the saved data from the default save location
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            // Set the position of the player to the position from the saved data
            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;
            FindAnyObjectByType<CinemachineConfiner2D>().BoundingShape2D = GameObject.Find(saveData.mapBoundary).GetComponent<PolygonCollider2D>();
        }
        else
        {
            // If there is no data then save the game
            SaveGame();
        }
    }
}
