using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class PlayableGenerator : MonoBehaviour
{
    [SerializeField] private GameObject PlatformPrefab; //gets the prefab from unity
    [SerializeField] Transform platformParent;
    [SerializeField] int startingPlatformMovement = 12;
    [SerializeField] float platformLength = 10f;
    // GameObject[] platforms = new GameObject[5];
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] float minMoveSpeed = 2f;
    [SerializeField] float maxMoveSpeed = 16f;
    [SerializeField] float minGravity = -20f;
    [SerializeField] float maxGravity = 2f;

   
    List<GameObject> platforms = new List<GameObject>();

    void Start()
    {

        for (int i = 0; i < startingPlatformMovement; i++)
        {
            SpawnPlatform();

        }
    }
    void Update()
    {
        MovePlatforms();
    }
    public void PlatformMoveSpeed(float speedAmount)
    {
       
        float newMoveSpeed = moveSpeed + speedAmount;
        newMoveSpeed = Mathf.Clamp(newMoveSpeed, minMoveSpeed, maxMoveSpeed);
        //moveSpeed += speedAmount;
        if (moveSpeed != newMoveSpeed)
        {
            moveSpeed = newMoveSpeed;
            float newGravityZ = Physics.gravity.z - speedAmount;
            newGravityZ = Mathf.Clamp(newGravityZ, minGravity, maxGravity);
            Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, newGravityZ);
        
        }

    }

    private void SpawnPlatform()
    {
        float spawnPositionZ = SpawnPositionZHesapla();
        Vector3 platformSpawnPos = new Vector3(transform.position.x, transform.position.y, spawnPositionZ);
        GameObject newPlatform = Instantiate(PlatformPrefab, platformSpawnPos, Quaternion.identity, platformParent);
        //platforms[i] = newPlatform;
        platforms.Add(newPlatform);
    }


    void MovePlatforms()
    {
        for (int i = 0; i < platforms.Count; i++)
        {
            GameObject platform = platforms[i];
            platform.transform.Translate(-transform.forward * (moveSpeed * Time.deltaTime));
            if (platform.transform.position.z <= Camera.main.transform.position.z - platformLength)
            {
                platforms.Remove(platform);
                Destroy(platform);
                SpawnPlatform();
            }

        }

    }
    float SpawnPositionZHesapla()
    {
        float spawnPositionZ; //To hold the z position of each platform
        if (platforms.Count == 0)
        {
            spawnPositionZ = transform.position.z;
        }
        else
        {
            spawnPositionZ = platforms[platforms.Count - 1].transform.position.z + platformLength;
        }
        return spawnPositionZ;
    }
}

