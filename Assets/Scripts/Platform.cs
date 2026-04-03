
//using NUnit.Framework;
//using UnityEngine;
//using System.Collections.Generic;

//public class Platform : MonoBehaviour
//{
//    List <int> availableLanes = new List<int> { 0 , 1, 2 };
//    [SerializeField] float[] lanes = {3f, 0f, -3f};
//    [SerializeField] GameObject FencePrefab;
//    [SerializeField] GameObject ApplePrefab;
//    [SerializeField] GameObject CoinPrefab;
//    void Start()
//    {
//        SpawnFence();
//        SpawnApple();
//        SpawnCoin();
//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }

//    void SpawnFence()
//    {
//        int FencesToSpawn = Random.Range(0, lanes.Length); //this is for the for loop
//        for (int i = 0; i < FencesToSpawn; i++)
//        {
//            if (availableLanes .Count <= 0) break;
//            int randomLaneIndex = Random.Range(0, lanes.Length); //this is for random spawn
//            int selectedLane = availableLanes[randomLaneIndex];

//            Vector3 FenceSpawnPosition = new Vector3(lanes[randomLaneIndex], transform.position.y, transform.position.z);
//            Instantiate(FencePrefab, FenceSpawnPosition, Quaternion.identity, this.transform);
//        }
//    }

//    void SpawnApple()
//    {
//        int ApplesToSpawn = Random.Range(0, lanes.Length); //this is for the for loop
//        for (int i = 0; i < ApplesToSpawn; i++)
//        {
//            int randomLaneIndex = Random.Range(0, lanes.Length); //this is for random spawn

//            Vector3 AppleSpawnPosition = new Vector3(lanes[randomLaneIndex], transform.position.y, transform.position.z);
//            Instantiate(ApplePrefab, AppleSpawnPosition, Quaternion.identity, this.transform);
//        }
//    }

//    void SpawnCoin()
//    {
//        int CoinToSpawn = Random.Range(0, lanes.Length); //this is for the for loop
//        for (int i = 0; i < CoinToSpawn; i++)
//        {
//            int randomLaneIndex = Random.Range(0, lanes.Length); //this is for random spawn

//            Vector3 CoinSpawnPosition = new Vector3(lanes[randomLaneIndex], transform.position.y, transform.position.z);
//            Instantiate(CoinPrefab, CoinSpawnPosition, Quaternion.identity, this.transform);
//        }
//    }

//}


using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    List<int> availableLanes = new List<int> { 0, 1, 2 };

    [SerializeField] float[] lanes = { -3f, 0f, 3f };
    [SerializeField] GameObject fencePrefab;
    [SerializeField] GameObject applePrefab;
    [SerializeField] GameObject coinPrefab;
    
    [SerializeField] float appleSpawnchance = 0.5f;
    [SerializeField] float coinSpawnchance = 0.3f;



    void Start()
    {
        SpawnFence();
        SpawnApple();
        SpawnCoin();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnFence()
    {
        int fencesToSpawn = Random.Range(0, lanes.Length);
        for (int i = 0; i < fencesToSpawn; i++)
        {
            if (availableLanes.Count <= 0) break;


            int selectedLane = SelectedLane();
            //int randomLaneIndex = Random.Range(0, lanes.Length);
            Vector3 fenceSpawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
            Instantiate(fencePrefab, fenceSpawnPosition, Quaternion.identity, this.transform);
        }








        //int randomLaneIndex = Random.Range(0, lanes.Length);
        //Vector3 fenceSpawnPosition = new Vector3(lanes[randomLaneIndex],transform.position.y,transform.position.z);
        //Instantiate(fencePrefab, fenceSpawnPosition, Quaternion.identity,this.transform);

    }
    void SpawnApple()
    {
        int selectedLane = SelectedLane();
        //int applesToSpawn = Random.Range(0, lanes.Length);

        //int randomLaneIndex = Random.Range(0, lanes.Length);
        Vector3 appleSpawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
        Instantiate(applePrefab, appleSpawnPosition, Quaternion.identity, this.transform);

    }

    void SpawnCoin()
    {
        int selectedLane = SelectedLane();
        //int coinsToSpawn = Random.Range(0, lanes.Length);

        //    int randomLaneIndex = Random.Range(0, lanes.Length);
        Vector3 coinSpawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
        Instantiate(coinPrefab, coinSpawnPosition, Quaternion.identity, this.transform);


    }

    int SelectedLane()
    {
        int randomLaneIndex = Random.Range(0, availableLanes.Count);
        int selectedLane = availableLanes[randomLaneIndex];
        availableLanes.RemoveAt(randomLaneIndex);
        return selectedLane;
    }


}