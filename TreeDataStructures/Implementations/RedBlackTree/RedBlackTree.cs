using TreeDataStructures.Core;

namespace TreeDataStructures.Implementations.RedBlackTree;

public class RedBlackTree<TKey, TValue> : BinarySearchTreeBase<TKey, TValue, RbNode<TKey, TValue>>
    where TKey : IComparable<TKey>
{
    protected override void RemoveNode(RbNode<TKey, TValue> node)
    {
        RbNode<TKey, TValue>? parent = node.Parent;
        RbNode<TKey, TValue>? new_child;
        if (node.Left == null) {
            new_child = node.Right;
            Transplant(node, new_child);
        } else if (node.Right == null) {
            new_child = node.Left;
            Transplant(node, new_child);
        } else {
            new_child = node.Right;
            while (new_child.Left != null) {
                new_child = new_child.Left;
            }
            Transplant(new_child, new_child.Right);
            Transplant(node, new_child);
            new_child.Right = node.Right;
            new_child.Right?.Parent = new_child;
            new_child.Left = node.Left;
            new_child.Left.Parent = new_child;
        }
        if (node.Color == RbColor.Black) {
            OnNodeRemoved(parent, new_child);
        }
    }
    protected override RbNode<TKey, TValue> CreateNode(TKey key, TValue value)
    {
        return new(key, value);
    }
    
    protected override void OnNodeAdded(RbNode<TKey, TValue> newNode)
    {
        var node = newNode;
        while (node.Parent != null && node.Parent.Color == RbColor.Red) {
            var grand = node.Parent.Parent;
            var uncle = node.Parent.IsLeftChild ? grand.Right : grand.Left;
            if (uncle != null && uncle.Color == RbColor.Red) {
                node.Parent.Color = uncle.Color = RbColor.Black;
                grand.Color = RbColor.Red;
                node = grand;
            } else if (node.Parent.IsLeftChild) {
                if (node.IsRightChild) {
                    node = node.Parent;
                    RotateLeft(node);
                }
                node.Parent.Color = RbColor.Black;
                grand.Color = RbColor.Red;
                RotateRight(grand);
            } else {
                if (node.IsLeftChild) {
                    node = node.Parent;
                    RotateRight(node);
                }
                node.Parent.Color = RbColor.Black;
                grand.Color = RbColor.Red;
                RotateLeft(grand);
            }
        }
        Root.Color = RbColor.Black;
    }
    protected override void OnNodeRemoved(RbNode<TKey, TValue>? parent, RbNode<TKey, TValue>? child)
    {
        if (child == null) {
            child = parent;
        }
        while (child?.Color == RbColor.Black && child.Parent != null) {
            var p = child.Parent;
            var sibling = child.IsLeftChild ? p.Right : p.Left;
            if (sibling == null) {
                break;  // not reachable
            }
            if (child.IsLeftChild) {
                if (sibling.Color == RbColor.Red) {
                    sibling.Color = RbColor.Black;
                    p.Color = RbColor.Red;
                    RotateLeft(p);
                    sibling = p.Right;
                }
                if (sibling == null) {
                    child = p;
                    continue;
                }
                if ((sibling.Left?.Color ?? RbColor.Black) == RbColor.Black &&
                        (sibling.Right?.Color ?? RbColor.Black) == RbColor.Black) {
                    sibling.Color = RbColor.Red;
                    child = p;
                } else {
                    if ((sibling.Right?.Color ?? RbColor.Black) == RbColor.Black) {
                        sibling.Left?.Color = RbColor.Black;
                        sibling.Color = RbColor.Red;
                        RotateRight(sibling);
                    }
                    sibling.Color = p.Color;
                    p.Color = RbColor.Black;
                    sibling.Right?.Color = RbColor.Black;
                    RotateLeft(p);
                    child = Root;
                }
            } else {
                if (sibling.Color == RbColor.Red) {
                    sibling.Color = RbColor.Black;
                    p.Color = RbColor.Red;
                    RotateRight(p);
                    sibling = p.Left;
                }
                if (sibling == null) {
                    child = p;
                    continue;
                }
                if ((sibling.Left?.Color ?? RbColor.Black) == RbColor.Black &&
                        (sibling.Right?.Color ?? RbColor.Black) == RbColor.Black) {
                    sibling.Color = RbColor.Red;
                    child = p;
                } else {
                    if ((sibling.Left?.Color ?? RbColor.Black) == RbColor.Black) {
                        sibling.Right?.Color = RbColor.Black;
                        sibling.Color = RbColor.Red;
                        RotateLeft(sibling);
                    }
                    sibling.Color = p.Color;
                    p.Color = RbColor.Black;
                    sibling.Left?.Color = RbColor.Black;
                    RotateRight(p);
                    child = Root;
                }
            }
        }
        child?.Color = RbColor.Black;
        Root?.Color = RbColor.Black;
    }
}