using UnityEngine;

public class ShelvItemsSpawner : MonoBehaviour
{
    [SerializeField] Transform itemsHolder;
    [SerializeField] Transform[] spawnPositions;
    [SerializeField] GameObject[] items;

    public void SpawnItems()
    {
        foreach (Transform spawnPos in spawnPositions)
        {
            int randomIndex = Random.Range(0, items.Length);
            Instantiate(items[randomIndex], spawnPos.position, spawnPos.rotation, itemsHolder);
        }
    }
}
