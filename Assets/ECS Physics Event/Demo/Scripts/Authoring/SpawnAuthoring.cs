using Unity.Entities;
using UnityEngine;

public class SpawnAuthoring : MonoBehaviour
{
    public GameObject prefab;
}

public class SpawnBaking : Baker<SpawnAuthoring>
{
    public override void Bake(SpawnAuthoring authoring)
    {
        var entity = GetEntity(TransformUsageFlags.None);
        var ballPrefab = GetEntity(authoring.prefab, TransformUsageFlags.Dynamic);

        AddComponent(entity, new SpawnPrefab
        {
            Prefab = ballPrefab
        });
    }
}
