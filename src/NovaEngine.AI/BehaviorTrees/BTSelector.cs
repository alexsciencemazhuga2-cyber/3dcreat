namespace NovaEngine.AI.BehaviorTrees;

public sealed class BTSelector : BTComposite
{
    public BTSelector(params BTNode[] children) : base(children)
    {
    }

    public override BTStatus Tick(BTBlackboard blackboard)
    {
        foreach (BTNode child in Children)
        {
            BTStatus status = child.Tick(blackboard);
            if (status == BTStatus.Success || status == BTStatus.Running)
            {
                return status;
            }
        }
        return BTStatus.Failure;
    }
}
