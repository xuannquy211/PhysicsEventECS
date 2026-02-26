using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

public partial class SpawnSystem : SystemBase
{
    NativeReference<float> timer;

    protected override void OnCreate()
    {
        RequireForUpdate<SpawnPrefab>();

        timer = new NativeReference<float>(Allocator.Persistent);
    }

    protected override void OnUpdate()
    {
        if(timer.Value > 0f)
        {
            var deltaTime = SystemAPI.Time.DeltaTime;
            timer.Value -= deltaTime;
            return;
        }

        var pos = new float3(UnityEngine.Random.Range(-5f, 5f), 10f, 0f);
        var spawnPrefab = SystemAPI.GetSingleton<SpawnPrefab>();
        var ball = EntityManager.Instantiate(spawnPrefab.Prefab);
        var transform = SystemAPI.GetComponentRW<LocalTransform>(ball);
        transform.ValueRW.Position = pos;

        timer.Value = 0.5f;
    }

    protected override void OnDestroy()
    {
        timer.Dispose();
    }
}
