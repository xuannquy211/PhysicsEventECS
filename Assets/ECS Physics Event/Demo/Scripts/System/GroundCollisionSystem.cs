using Unity.Entities;

public partial class GroundCollisionSystem : HandleCollisionEventSystem<GroundTag>
{
    public override void OnCollisionEnter(Entity self, Entity target)
    {
        EntityCommandBuffer.DestroyEntity(target);
    }

    public override void OnCollisionStay(Entity self, Entity target)
    {
        
    }

    public override void OnCollisionExit(Entity self, Entity target)
    {
        
    }
}
