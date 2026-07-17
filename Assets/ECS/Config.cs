using UnityEngine;
using Unity.Entities;

public struct Config : IComponentData
{
    public Entity Prefab;//カプセルのプレハブ
    public float SpawnRadius;//生成範囲
    public int SpawnCount;//生成数
    public uint RandomSeed;//乱数シード値
}
