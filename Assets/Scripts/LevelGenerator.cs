//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;


//public class LevelGenerator : MonoBehaviour
//{
//    [SerializeField] GameObject platformPrefab; //this will get prefab from unity
//    [SerializeField] int startingPlatformAmount = 12;
//    [SerializeField] Transform transformParent; //to make all platforms to be the child
//    [SerializeField] float platformLenght = 10f;
//    //[SerializeField] GameObject[] platforms = new GameObject[12];
//    [SerializeField] float moveSpeed;
//    List<GameObject> platformList = new List<GameObject>();
//    void Start()
//    {
//        //float spawnPosZ;

//        //First we will instantiate the platform
//        for (int i = 0; i <  startingPlatformAmount; i++)
//        { 
//            float spawnPosZ = SpawnPosZCalculate();
//            Vector3 platformSpawnPos = new Vector3(transform.position.x , transform.position.y , spawnPosZ);
//            GameObject newPlatform = Instantiate(platformPrefab, platformSpawnPos, Quaternion.identity , transformParent);
//            //platforms[i] = newPlatform;
//            platformList.Add(newPlatform);
//        }

//    }




//    float SpawnPosZCalculate()
//    {
//        float spawnPosZ;
//        if (platformList.Count == 0)
//        {
//            spawnPosZ = -transform.position.z;
//        }
//        else
//        {
//            spawnPosZ = platformList[platformList.Count - 1].transform.position.z + platformLenght;
//        }

//        return spawnPosZ;
//    }



//    void Update()
//    {
//       movePlatforms();
//    }

//    private void movePlatforms()
//    {
//        for (int i = 0;i < platformList.Count;i++)
//        {

//            GameObject platform = platformList[i];

//            platform.transform.Translate(-transform.forward * (moveSpeed * Time.deltaTime));

//            Destroy(currentPLat)

//            SpawnPosZCalculate();

//        }

//    }


//}


using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Manager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] GameObject platform;
    [SerializeField] Transform platformParent;
    [SerializeField] int startingPlatformMovement = 12;
    [SerializeField] float platformLength = 10f;
    [SerializeField] float moveSpeed = 1.0f;
    List<GameObject> platforms = new List<GameObject>();


    void Start()
    {

        for (int i = 0; i < startingPlatformMovement; i++)
        {



            SpawnPlatform();

        }
    }

    private void SpawnPlatform()
    {
        float spawnPosZ = CalculateZ();
        Vector3 newPosition = transform.position + new Vector3(transform.position.x, transform.position.y, spawnPosZ);


        GameObject newPlatform = Instantiate(platform, newPosition, Quaternion.identity, platformParent);
        platforms.Add(newPlatform);
    }

    // Update is called once per frame
    void Update()
    {
        MovePlatforms();
    }

    void MovePlatforms()
    {
        for (int i = 0; i < platforms.Count; i++)
        {
            GameObject currentPlatform = platforms[i];
            currentPlatform.transform.Translate(-transform.forward * (moveSpeed * Time.deltaTime));

            if (currentPlatform.transform.position.z <= Camera.main.transform.position.z - platformLength)
            {
                platforms.Remove(currentPlatform);
                Destroy(currentPlatform);
                SpawnPlatform();
            }
        }
    }

    float CalculateZ()
    {
        float tempspawnPosZ;
        if (platforms.Count == 0)
        {
            tempspawnPosZ = transform.position.z;
        }
        else
        {
            tempspawnPosZ = platforms[platforms.Count - 1].transform.position.z + platformLength;
        }

        return tempspawnPosZ;

    }
}
