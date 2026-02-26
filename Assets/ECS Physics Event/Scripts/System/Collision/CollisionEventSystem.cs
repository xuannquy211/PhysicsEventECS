using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

[UpdateInGroup(typeof(FixedStepSimulationSystemGroup), OrderLast = true)]
internal partial struct CollisionEventSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<SimulationSingleton>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var tagLookup = SystemAPI.GetComponentLookup<CollisionEventImproveTag>();
        var containerLookup = SystemAPI.GetBufferLookup<CollisionEventContainer>();
        
        state.Dependency = new CollisionEventImproveJob()
        {
            tagLookup = tagLookup,
            eventContainerLookup = containerLookup
        }.Schedule(SystemAPI.GetSingleton<SimulationSingleton>(), state.Dependency);
        state.Dependency.Complete();
    }
}

public struct CollisionEventImproveJob : ICollisionEventsJob
{
    public ComponentLookup<CollisionEventImproveTag> tagLookup;
    public BufferLookup<CollisionEventContainer> eventContainerLookup;
    
    public void Execute(CollisionEvent collisionEvent)
    {
        if (tagLookup.HasComponent(collisionEvent.EntityA)) AddEntityEvent(collisionEvent.EntityA, collisionEvent.EntityB);
        if(tagLookup.HasComponent(collisionEvent.EntityB)) AddEntityEvent(collisionEvent.EntityB, collisionEvent.EntityA);
    }

    void AddEntityEvent(Entity self, Entity target)
    {
        eventContainerLookup[self].Add(new CollisionEventContainer()
        {
            entity = target
        });
    }
}