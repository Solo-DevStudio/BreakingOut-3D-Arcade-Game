using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Brick Prefabs")]
    public GameObject pinkBrick;
    public GameObject cyanBrick;
    public GameObject yellowBrick;

    [Header("Grid Settings")]
    public Vector3 startPosition = new Vector3(-7f, 5f, 0f); // The top-left corner of your grid
    public float spacingX = 2.0f; // Distance between bricks horizontally
    public float spacingY = 1.0f; // Distance between bricks vertically

    [Header("Level Layout")]
    [Tooltip("Use P=Pink, C=Cyan, Y=Yellow, 0=Empty Space")]
    public string[] levelRows;

    void Start()
    {
        GenerateLevel();
    }

    public void GenerateLevel()
    {
        // Loop through every row you typed in the inspector
        for (int row = 0; row < levelRows.Length; row++)
        {
            string currentRow = levelRows[row];

            // Loop through every letter in that specific row
            for (int col = 0; col < currentRow.Length; col++)
            {
                char brickType = currentRow[col]; // Look at the single letter

                // Calculate the exact 3D position for this specific grid slot
                Vector3 spawnPos = new Vector3(
                    startPosition.x + (col * spacingX),
                    startPosition.y - (row * spacingY), // Subtract Y to move downwards row by row
                    startPosition.z
                );

                // Spawn the correct neon brick based on the letter!
                if (brickType == 'P' && pinkBrick != null)
                {
                    Instantiate(pinkBrick, spawnPos, Quaternion.identity, transform);
                }
                else if (brickType == 'C' && cyanBrick != null)
                {
                    Instantiate(cyanBrick, spawnPos, Quaternion.identity, transform);
                }
                else if (brickType == 'Y' && yellowBrick != null)
                {
                    Instantiate(yellowBrick, spawnPos, Quaternion.identity, transform);
                }
                // If the letter is '0', it simply skips and leaves an empty space!
            }
        }
    }
}