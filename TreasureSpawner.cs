using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreasureSpawner : MonoBehaviour
{
    public GameObject treasureChestPrefab; // Assign the prefab in the inspector
    public Vector2 spawnAreaMin; // Minimum x, y coordinates of the spawn area
    public Vector2 spawnAreaMax; // Maximum x, y coordinates of the spawn area

    void Start()
    {
        PlaceTreasureChest();
    }

    void PlaceTreasureChest()
    {
        // Generate random x and y within the defined spawn area
        float randomX = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
        float randomY = Random.Range(spawnAreaMin.y, spawnAreaMax.y);

        Vector2 spawnPosition = new Vector2(randomX, randomY);

        // Instantiate the treasure chest at the random position
        Instantiate(treasureChestPrefab, spawnPosition, Quaternion.identity);
    }
}