using Unity.Entities;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PhysicsEventAuthoring : MonoBehaviour
{
    public Collider collider;
}

public class PhysicsEventBaking : Baker<PhysicsEventAuthoring>
{
    public override void Bake(PhysicsEventAuthoring authoring)
    {
        if (!authoring.collider.providesContacts) return;
        
        var entity = GetEntity(TransformUsageFlags.None);
        if(!authoring.collider.isTrigger)
        {
            AddComponent<CollisionEventImproveTag>(entity);

            AddBuffer<CollisionEventContainer>(entity);
            AddBuffer<CollisionEnterContainer>(entity);
            AddBuffer<CollisionStayContainer>(entity);
            AddBuffer<CollisionExitContainer>(entity);
        }
        else
        {
            AddComponent<TriggerEventImproveTag>(entity);

            AddBuffer<TriggerEventContainer>(entity);
            AddBuffer<TriggerEnterContainer>(entity);
            AddBuffer<TriggerStayContainer>(entity);
            AddBuffer<TriggerExitContainer>(entity);
        }
    }
}
