namespace NovaEngine.AI.BehaviorTrees;

public abstract class BTNode
{
    public abstract BTStatus Tick(BTBlackboard blackboard);
}
