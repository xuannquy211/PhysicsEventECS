using Unity.Collections;
using Unity.Entities;

[UpdateInGroup(typeof(FixedStepSimulationSystemGroup), OrderLast = true)]
[UpdateBefore(typeof(CollisionEventSystem))]
public abstract partial class HandleCollisionEventSystem<T> : SystemBase where T : unmanaged, IComponentData
{
    protected EntityCommandBuffer EntityCommandBuffer;

    protected override void OnUpdate()
    {
        EntityCommandBuffer = new EntityCommandBuffer(Allocator.Temp);
        var tLookUp = SystemAPI.GetComponentLookup<T>();
        
        foreach (var (eventData, entity) in SystemAPI.Query<DynamicBuffer<CollisionEnterContainer>>().WithEntityAccess())
        {
            if (tLookUp.HasComponent(entity))
            {
                foreach (var data in eventData)
                {
                    if(data.entity == Entity.Null) continue;
                    OnCollisionEnter(entity, data.entity);
                }
            }
        }
        
        foreach (var (eventData, entity) in SystemAPI.Query<DynamicBuffer<CollisionStayContainer>>().WithEntityAccess())
        {
            if (tLookUp.HasComponent(entity))
            {
                foreach (var data in eventData)
                {
                    if(data.entity == Entity.Null) continue;
                    OnCollisionStay(entity, data.entity);
                }
            }
        }
        
        foreach (var (eventData, entity) in SystemAPI.Query<DynamicBuffer<CollisionExitContainer>>().WithEntityAccess())
        {
            if (tLookUp.HasComponent(entity))
            {
                foreach (var data in eventData)
                {
                    if(data.entity == Entity.Null) continue;
                    OnCollisionExit(entity, data.entity);
                }
            }
        }
        
        EntityCommandBuffer.Playback(EntityManager);
        EntityCommandBuffer.Dispose();
    }
    
    public virtual void OnCollisionEnter(Entity self, Entity target){}
    public virtual void OnCollisionStay(Entity self, Entity target){}
    public virtual void OnCollisionExit(Entity self, Entity target){}
}
