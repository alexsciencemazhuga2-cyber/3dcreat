namespace NovaEngine.AI.BehaviorTrees;

public sealed class BTDecorator : BTNode
{
    private readonly BTNode _child;
    private readonly Func<BTBlackboard, bool> _predicate;

    public BTDecorator(BTNode child, Func<BTBlackboard, bool> predicate)
    {
        _child = child;
        _predicate = predicate;
    }

    public override BTStatus Tick(BTBlackboard blackboard) => _predicate(blackboard) ? _child.Tick(blackboard) : BTStatus.Failure;
}
