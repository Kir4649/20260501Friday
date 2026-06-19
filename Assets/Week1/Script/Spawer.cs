using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class Spawer : MonoBehaviour
{

    public Transform spawnPoints;

    public GameObject[] wallPrefabs;

    

    private float time;
    private float IntervalTime;

    void Start()
    {
        StartCoroutine(SpawnWall());
        time = 2.0f;
        IntervalTime = 2.0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator SpawnWall()
    {
        while (true)
        {
            //ç°âÒèoåªÇ≥ÇπÇÈï«ÇÃêî(1Å`3)
            int wallCount = Random.Range(1, 5);

                GameObject randomWall = wallPrefabs[Random.Range(0, wallPrefabs.Length)];
                Instantiate(
                   randomWall,
                   spawnPoints.transform.position,
                   randomWall.transform.rotation);
            yield return new WaitForSeconds(IntervalTime);
        }
    }
}
