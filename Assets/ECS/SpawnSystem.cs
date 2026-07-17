using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

public partial struct SpawnSystem :ISytem
{
   public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<Config>();
    }

    public void OnUpdate(ref SystemState state)
    {
        //var config = SystemAPI.GetSingleton<Config>();
        //var instances = state.EntityManager.Instantiate
        //    (config.Prefab, config.SpawnCount, Allocator.Temp);

    }
}
