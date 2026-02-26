using Unity.Entities;

public struct CollisionEventImproveTag : IComponentData
{
}

public struct CollisionEventContainer : IBufferElementData
{
    public Entity entity;
}

public struct CollisionEnterContainer : IBufferElementData
{
    public Entity entity;
}

public struct CollisionStayContainer : IBufferElementData
{
    public Entity entity;
}

public struct CollisionExitContainer : IBufferElementData
{
    public Entity entity;
}

public struct TriggerEventImproveTag : IComponentData
{
}

public struct TriggerEventContainer : IBufferElementData
{
    public Entity entity;
}

public struct TriggerEnterContainer : IBufferElementData
{
    public Entity entity;
}

public struct TriggerStayContainer : IBufferElementData
{
    public Entity entity;
}

public struct TriggerExitContainer : IBufferElementData
{
    public Entity entity;
}
