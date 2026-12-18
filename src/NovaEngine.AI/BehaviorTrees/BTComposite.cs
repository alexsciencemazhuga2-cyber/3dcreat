namespace NovaEngine.AI.BehaviorTrees;

public abstract class BTComposite : BTNode
{
    private readonly List<BTNode> _children = new();

    protected BTComposite(params BTNode[] children) => _children.AddRange(children);

    public IReadOnlyList<BTNode> Children => _children;

    public void AddChild(BTNode child)
    {
        ArgumentNullException.ThrowIfNull(child);
        _children.Add(child);
    }
}
