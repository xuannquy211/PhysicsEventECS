using Unity.Collections;
using Unity.Entities;

[UpdateInGroup(typeof(FixedStepSimulationSystemGroup), OrderLast = true)]
[UpdateBefore(typeof(TriggerEventSystem))]
public abstract partial class HandleTriggerEventSystem<T> : SystemBase where T : unmanaged, IComponentData
{
    protected EntityCommandBuffer EntityCommandBuffer;

    protected override void OnUpdate()
    {
        EntityCommandBuffer = new EntityCommandBuffer(Allocator.Temp);
        var tLookUp = SystemAPI.GetComponentLookup<T>();
        
        foreach (var (eventData, entity) in SystemAPI.Query<DynamicBuffer<TriggerEnterContainer>>().WithEntityAccess())
        {
            if (tLookUp.HasComponent(entity))
            {
                foreach (var data in eventData)
                {
                    if(data.entity == Entity.Null) continue;
                    OnTriggerEnter(entity, data.entity);
                }
            }
        }
        
        foreach (var (eventData, entity) in SystemAPI.Query<DynamicBuffer<TriggerStayContainer>>().WithEntityAccess())
        {
            if (tLookUp.HasComponent(entity))
            {
                foreach (var data in eventData)
                {
                    if(data.entity == Entity.Null) continue;
                    OnTriggerStay(entity, data.entity);
                }
            }
        }
        
        foreach (var (eventData, entity) in SystemAPI.Query<DynamicBuffer<TriggerExitContainer>>().WithEntityAccess())
        {
            if (tLookUp.HasComponent(entity))
            {
                foreach (var data in eventData)
                {
                    if(data.entity == Entity.Null) continue;
                    OnTriggerExit(entity, data.entity);
                }
            }
        }
        
        EntityCommandBuffer.Playback(EntityManager);
        EntityCommandBuffer.Dispose();
    }
    
    public virtual void OnTriggerEnter(Entity self, Entity target){}
    public virtual void OnTriggerStay(Entity self, Entity target){}
    public virtual void OnTriggerExit(Entity self, Entity target){}
}
