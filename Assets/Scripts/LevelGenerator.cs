using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class LevelGenerator : MonoBehaviour
{
    [SerializeField] GameObject platformPrefab; //this will get prefab from unity
    [SerializeField] int startingPlatformAmount = 12;
    [SerializeField] Transform transformParent; //to make all platforms to be the child
    [SerializeField] float platformLenght = 10f;
    //[SerializeField] GameObject[] platforms = new GameObject[12];
    [SerializeField] float moveSpeed;
    List<GameObject> platformList = new List<GameObject>();
    void Start()
    {
        //float spawnPosZ;

        //First we will instantiate the platform
        for (int i = 0; i <  startingPlatformAmount; i++)
        { 
            float spawnPosZ = SpawnPosZCalculate();
            Vector3 platformSpawnPos = new Vector3(transform.position.x , transform.position.y , spawnPosZ);
            GameObject newPlatform = Instantiate(platformPrefab, platformSpawnPos, Quaternion.identity , transformParent);
            //platforms[i] = newPlatform;
            platformList.Add(newPlatform);
        }

    }




    float SpawnPosZCalculate()
    {
        float spawnPosZ;
        if (platformList.Count == 0)
        {
            spawnPosZ = -transform.position.z;
        }
        else
        {
            spawnPosZ = platformList[platformList.Count - 1].transform.position.z + platformLenght;
        }

        return spawnPosZ;
    }
   
    
    
    void Update()
    {
       movePlatforms();
    }

    private void movePlatforms()
    {
        for (int i = 0;i < platformList.Count;i++)
        {
            
            GameObject platform = platformList[i];
            
            platform.transform.Translate(-transform.forward * (moveSpeed * Time.deltaTime));

           
        }

    }


}
