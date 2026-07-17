using Unity.Entities;
using UnityEngine;

public class ConfigAuthoring : MonoBehaviour
{
    public GameObject Prefab = null;
    public float SpawnRadius = 1;
    public int SpawnCount = 10;
    public uint RandomSeed = 100;

    class Baker : Baker<ConfigAuthoring>
    {
        public override void Bake(ConfigAuthoring authoring)
        {
            var data = new Config()
            {
                Prefab = GetEntity(authoring.Prefab, TransformUsageFlags.Dynamic),
                SpawnRadius = authoring.SpawnRadius,
                SpawnCount = authoring.SpawnCount,
                RandomSeed = authoring.RandomSeed

            };
            AddComponent(GetEntity(TransformUsageFlags.None), data);
        }
    }
}
