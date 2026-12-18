namespace NovaEngine.AI.BehaviorTrees;

public sealed class BTLeaf : BTNode
{
    private readonly Func<BTBlackboard, BTStatus> _action;

    public BTLeaf(Func<BTBlackboard, BTStatus> action) => _action = action;

    public override BTStatus Tick(BTBlackboard blackboard) => _action(blackboard);
}
