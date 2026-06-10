using UnityEngine;

public class HotdogSpawner : MonoBehaviour
{
    public GameObject hotdogPrefab; 
    public float spawnRate = 10f;    
    public float minY = -3f;        
    public float maxY = 5f;         

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnHotdog();
            timer = 0; 
        }
    }

    void SpawnHotdog()
    {
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(transform.position.x, randomY, 0);
        Instantiate(hotdogPrefab, spawnPos, Quaternion.identity);
    }
}