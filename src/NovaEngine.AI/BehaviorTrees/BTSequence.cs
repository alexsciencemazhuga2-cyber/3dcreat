namespace NovaEngine.AI.BehaviorTrees;

public sealed class BTSequence : BTComposite
{
    public BTSequence(params BTNode[] children) : base(children)
    {
    }

    public override BTStatus Tick(BTBlackboard blackboard)
    {
        foreach (BTNode child in Children)
        {
            BTStatus status = child.Tick(blackboard);
            if (status == BTStatus.Running)
            {
                return BTStatus.Running;
            }
            if (status != BTStatus.Success)
            {
                return BTStatus.Failure;
            }
        }
        return BTStatus.Success;
    }
}
