using UnityEngine;
using System.Collections;
public class ObstacleSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] GameObject[] obstaclePrefabs;
    [SerializeField] float spawnTime = 2f;
    [SerializeField] float spawnWidth = 4f;



    int obstacleSpawned = 0;


    void Start()
    {
        //while (obstacleSpawned < 5)
        //{
        // Instantiate(obstaclePrefab,transform.position, Quaternion.identity);
        // obstacleSpawned++;
        //}

        StartCoroutine(SpawnObstacleRoutine());
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator SpawnObstacleRoutine()
    {
        //while (obstacleSpawned < 5)
        while (true)
        {
            GameObject obstaclePrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];



            yield return new WaitForSeconds(spawnTime);

            Vector3 spawnPosition = new Vector3(Random.Range(-spawnWidth, spawnWidth), transform.position.y, transform.position.z);


            //Instantiate(obstaclePrefab,transform.position, Quaternion.identity);
            Instantiate(obstaclePrefab, transform.position, Random.rotation);
            //obstacleSpawned++;

        }
    }

}