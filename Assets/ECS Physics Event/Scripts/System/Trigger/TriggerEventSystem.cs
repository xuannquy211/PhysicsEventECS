using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

[UpdateInGroup(typeof(FixedStepSimulationSystemGroup), OrderLast = true)]
internal partial struct TriggerEventSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<SimulationSingleton>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var tagLookup = SystemAPI.GetComponentLookup<TriggerEventImproveTag>();
        var containerLookup = SystemAPI.GetBufferLookup<TriggerEventContainer>();
        
        state.Dependency = new TriggerEventImproveJob()
        {
            tagLookup = tagLookup,
            eventContainerLookup = containerLookup
        }.Schedule(SystemAPI.GetSingleton<SimulationSingleton>(), state.Dependency);
        state.Dependency.Complete();
    }
}

public struct TriggerEventImproveJob : ITriggerEventsJob
{
    public ComponentLookup<TriggerEventImproveTag> tagLookup;
    public BufferLookup<TriggerEventContainer> eventContainerLookup;
    
    public void Execute(TriggerEvent triggerEvent)
    {
        if (tagLookup.HasComponent(triggerEvent.EntityA)) AddEntityEvent(triggerEvent.EntityA, triggerEvent.EntityB);
        if(tagLookup.HasComponent(triggerEvent.EntityB)) AddEntityEvent(triggerEvent.EntityB, triggerEvent.EntityA);
    }

    void AddEntityEvent(Entity self, Entity target)
    {
        eventContainerLookup[self].Add(new TriggerEventContainer()
        {
            entity = target
        });
    }
}