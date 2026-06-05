using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Spower : MonoBehaviour
{
    //落とすプレハブ
    public List<GameObject> prefabs = new List<GameObject>();

    //スポーン範囲
    public Vector3 spawnArea = Vector3.zero;
    public Vector3 spawnAreaSize = new Vector3(10, 0, 10);//xz平面の広さ

    public float Dropheight = 10f; //落とす高さ
    public float previewTime = 1f;   // 予告が出てから落下するまでの時間

    public float spawnInterval = 2f;//生成の感覚
    private float timer = 0f;
    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            StartCoroutine(SpawnPrefab());

            timer = 0f;
        }
    }

    private IEnumerator SpawnPrefab()
    {
        if (prefabs == null || prefabs.Count == 0) yield break;

        // ランダムなX,Z位置を決定
        float randomX = Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2);
        float randomZ = Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2);

        // 実際のスポーン位置
        Vector3 spawnPos = new Vector3(
            spawnArea.x + randomX,
            spawnArea.y + Dropheight,
            spawnArea.z + randomZ
        );
        GameObject preview = null;

        // ランダムなプレハブを選択
        int index = Random.Range(0, prefabs.Count);
        GameObject prefabToSpawn = prefabs[index];
        Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);// フルーツを生成
    }

    // シーン上に範囲を可視化
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 pos = new Vector3(spawnArea.x, spawnArea.y, spawnArea.z);
        Gizmos.DrawWireCube(pos, new Vector3(spawnAreaSize.x, 0.1f, spawnAreaSize.z));
    }
}
