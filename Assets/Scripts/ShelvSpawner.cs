using UnityEngine;

public class ShelvSpawner : MonoBehaviour
{
    [SerializeField] Transform shelvHolder;
    [SerializeField] Transform[] spawnPositions;
    [SerializeField] GameObject shelvPrefab;
    [SerializeField] Material[] shelvMaterials;

    private void Start()
    {
        SpawnItems();
    }

    [ContextMenu("Spawn Shelves")]
    public void SpawnItems()
    {
        foreach (Transform spawnPos in spawnPositions)
        {
            var shelv = Instantiate(shelvPrefab, spawnPos.position, spawnPos.rotation, shelvHolder);
            shelv.GetComponent<ShelvItemsSpawner>().SpawnItems();
            shelv.GetComponent<MeshRenderer>().material = shelvMaterials[Random.Range(0, shelvMaterials.Length)];
        }
    }
}
