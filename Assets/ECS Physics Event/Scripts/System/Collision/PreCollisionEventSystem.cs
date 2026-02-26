using System.Linq;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

[UpdateInGroup(typeof(FixedStepSimulationSystemGroup), OrderFirst = true)]
[UpdateBefore(typeof(CollisionEventSystem))]
internal partial struct PreCollisionEventSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        state.Dependency = new PreCollisionEventJob().Schedule(state.Dependency);
        state.Dependency.Complete();
    }
}

[BurstCompile(CompileSynchronously = true)]
public partial struct PreCollisionEventJob : IJobEntity
{
    public void Execute(DynamicBuffer<CollisionEventContainer> eventContainer,
        DynamicBuffer<CollisionEnterContainer> enterContainers, DynamicBuffer<CollisionStayContainer> stayContainers,
        DynamicBuffer<CollisionExitContainer> exitContainers)
    {
        //if (!tag.IsHandle) return;

        //Main Handle
        if (eventContainer.Length > 0)
        {
            exitContainers.Clear();

            //Init Exit State
            for (var i = 0; i < enterContainers.Length; i++)
            {
                if (enterContainers[i].entity == Entity.Null)
                {
                    enterContainers.RemoveAt(i);
                    i--;
                    continue;
                }
                var isCollision = false;

                foreach(var entityEvent in eventContainer)
                {
                    if (entityEvent.entity == enterContainers[i].entity)
                    {
                        isCollision = true;
                        break;
                    }
                }

                if (isCollision) continue;
                var entity = enterContainers[i].entity;
                enterContainers.RemoveAt(i);

                exitContainers.Add(new CollisionExitContainer
                {
                    entity = entity
                });
                i--;
            }
            for (var i = 0; i < stayContainers.Length; i++)
            {
                if (stayContainers[i].entity == Entity.Null)
                {
                    stayContainers.RemoveAt(i);
                    i--;
                    continue;
                }
                var isCollision = false;

                foreach(var entityEvent in eventContainer)
                {
                    if (entityEvent.entity == stayContainers[i].entity)
                    {
                        isCollision = true;
                        break;
                    }
                }

                if (isCollision) continue;
                var entity = stayContainers[i].entity;
                stayContainers.RemoveAt(i);

                exitContainers.Add(new CollisionExitContainer
                {
                    entity = entity
                });
                i--;
            }

            for (var i = 0; i < eventContainer.Length; i++)
            {
                var entity = eventContainer[i].entity;

                var enterIndex = IsInEnter(enterContainers, entity);
                var stayIndex = IsInStay(stayContainers, entity);
                if (stayIndex < 0)
                {
                    if (enterIndex >= 0)
                    {
                        enterContainers.RemoveAt(enterIndex);
                        stayContainers.Add(new CollisionStayContainer()
                        {
                            entity = entity
                        });
                    }
                    else
                    {
                        enterContainers.Add(new CollisionEnterContainer()
                        {
                            entity = entity
                        });
                    }
                }
            }
        }
        else
        {
            exitContainers.Clear();

            for (int i = 0; i < enterContainers.Length; i++)
            {
                exitContainers.Add(new CollisionExitContainer()
                {
                    entity = enterContainers[i].entity
                });
            }

            enterContainers.Clear();

            for (int i = 0; i < stayContainers.Length; i++)
            {
                exitContainers.Add(new CollisionExitContainer()
                {
                    entity = stayContainers[i].entity
                });
            }

            stayContainers.Clear();
        }

        //Finnaly
        eventContainer.Clear();
    }

    int IsInEnter(DynamicBuffer<CollisionEnterContainer> enterContainers, Entity target)
    {
        for (var i = 0; i < enterContainers.Length; i++)
        {
            if (enterContainers[i].entity == target) return i;
        }

        return -1;
    }

    int IsInStay(DynamicBuffer<CollisionStayContainer> stayContainers, Entity target)
    {
        for (var i = 0; i < stayContainers.Length; i++)
        {
            if (stayContainers[i].entity == target) return i;
        }

        return -1;
    }
}