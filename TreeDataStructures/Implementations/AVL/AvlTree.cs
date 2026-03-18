using TreeDataStructures.Core;

namespace TreeDataStructures.Implementations.AVL;

public class AvlTree<TKey, TValue> : BinarySearchTreeBase<TKey, TValue, AvlNode<TKey, TValue>>
    where TKey : IComparable<TKey>
{
    protected override AvlNode<TKey, TValue> CreateNode(TKey key, TValue value)
        => new(key, value);

    protected int GetDiff(AvlNode<TKey, TValue>? node)
    {
        if (node == null) { return 0; }
        int left_height = node.Left?.Height ?? 0;
        int right_height = node.Right?.Height ?? 0;
        return left_height - right_height;
    }

    protected void RotateLeft(AvlNode<TKey, TValue> x)
    {        
        base.RotateLeft(x);
        x.UpdateHeight();
        x.Parent.UpdateHeight();
    }

    protected void RotateRight(AvlNode<TKey, TValue> y)
    {        
        base.RotateRight(y);
        y.UpdateHeight();
        y.Parent.UpdateHeight();
    }
    
    protected override void OnNodeAdded(AvlNode<TKey, TValue> newNode)
    {
        AvlNode<TKey, TValue>? node = newNode.Parent;
        while (node != null)
        {
            node.UpdateHeight();
            int diff = GetDiff(node);
            if (diff == -2 || diff == 2)
            {
                if (diff == -2)
                {
                    if (GetDiff(node.Right) <= 0)
                    {
                        RotateLeft(node);
                    }
                    else
                    {
                        RotateBigLeft(node);
                    }
                }
                else
                {
                    if (GetDiff(node.Left) >= 0)
                    {
                        RotateRight(node);
                    }
                    else
                    {
                        RotateBigRight(node);
                    }
                }
                break;
            }
            if (diff == 0)
            {
                break;
            }
            node = node.Parent;
        }
    }

    protected override void OnNodeRemoved(AvlNode<TKey, TValue>? parent, AvlNode<TKey, TValue>? child)
    {
        AvlNode<TKey, TValue>? node = child ?? parent;
        while (node != null)
        {
            node.UpdateHeight();
            int diff = GetDiff(node);
            if (diff == -2 || diff == 2)
            {
                if (diff == -2)
                {
                    if (GetDiff(node.Right) <= 0)
                    {
                        RotateLeft(node);
                    }
                    else
                    {
                        RotateBigLeft(node);
                    }
                }
                else
                {
                    if (GetDiff(node.Left) >= 0)
                    {
                        RotateRight(node);
                    }
                    else
                    {
                        RotateBigRight(node);
                    }
                }
                node = node.Parent;
                diff = GetDiff(node);
            }
            if (diff == -1 || diff == 1)
            {
                break;
            }
            node = node.Parent;
        }
    }
}