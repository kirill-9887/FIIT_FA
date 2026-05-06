using System.Diagnostics.CodeAnalysis;
using TreeDataStructures.Implementations.BST;

namespace TreeDataStructures.Implementations.Splay;

public class SplayTree<TKey, TValue> : BinarySearchTree<TKey, TValue>
    where TKey : IComparable<TKey>
{
    protected override BstNode<TKey, TValue> CreateNode(TKey key, TValue value)
        => new(key, value);
    
    protected override void OnNodeAdded(BstNode<TKey, TValue> newNode)
    {
        Splay(newNode);
    }
    
    protected override void OnNodeRemoved(BstNode<TKey, TValue>? parent, BstNode<TKey, TValue>? child)
    {
    }
    
    public override bool ContainsKey(TKey key)
    {
        BstNode<TKey, TValue>? node = FindNode(key);
        Splay(node);
        return node != null;
    }
    
    public override bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        BstNode<TKey, TValue>? node = FindNode(key);
        if (node != null) {
            value = node.Value;
            Splay(node);
            return true;
        }
        value = default;
        return false;
    }
    
    protected void Splay(BstNode<TKey, TValue>? node)
    {
        if (node == null) {
            return;
        }
        while (node.Parent != null)
        {
            if (node.IsLeftChild)
                if (node.Parent.Parent == null)
                    RotateRight(node.Parent);
                else if (node.Parent.IsLeftChild)
                    RotateDoubleRight(node.Parent.Parent);
                else
                    RotateBigLeft(node.Parent.Parent);
            else
                if (node.Parent.Parent == null)
                    RotateLeft(node.Parent);
                else if (node.Parent.IsRightChild)
                    RotateDoubleLeft(node.Parent.Parent);
                else
                    RotateBigRight(node.Parent.Parent);
        }
    }
}
