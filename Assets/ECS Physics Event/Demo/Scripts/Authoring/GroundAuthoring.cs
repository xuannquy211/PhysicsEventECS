using Unity.Entities;
using UnityEngine;

public class GroundAuthoring : MonoBehaviour
{}

public class GroundBaking : Baker<GroundAuthoring>
{
    public override void Bake(GroundAuthoring authoring)
    {
        var entity = GetEntity(TransformUsageFlags.None);
        AddComponent<GroundTag>(entity);
    }
}
