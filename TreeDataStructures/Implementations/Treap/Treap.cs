using System.Diagnostics.CodeAnalysis;
using TreeDataStructures.Core;

namespace TreeDataStructures.Implementations.Treap;

public class Treap<TKey, TValue> : BinarySearchTreeBase<TKey, TValue, TreapNode<TKey, TValue>>
    where TKey : IComparable<TKey>
{
    /// <summary>
    /// Разрезает дерево с корнем <paramref name="root"/> на два поддерева:
    /// Left: все ключи <= <paramref name="key"/>
    /// Right: все ключи > <paramref name="key"/>
    /// </summary>
    protected virtual (TreapNode<TKey, TValue>? Left, TreapNode<TKey, TValue>? Right) Split(TreapNode<TKey, TValue>? root, TKey key)
    {
        if (root == null)
        {
            return (null, null);
        }
        if (Comparer.Compare(key, root.Key) > 0)
        {
            var (left, right) = Split(root.Right, key);
            root.Right = left;
            left?.Parent = root;
            right?.Parent = null;
            return (root, right);
        }
        else
        {
            var (left, right) = Split(root.Left, key);
            root.Left = right;
            left?.Parent = null;
            right?.Parent = root;
            return (left, root);
        }
    }

    /// <summary>
    /// Сливает два дерева в одно.
    /// Важное условие: все ключи в <paramref name="left"/> должны быть меньше ключей в <paramref name="right"/>.
    /// Слияние происходит на основе Priority (куча).
    /// </summary>
    protected virtual TreapNode<TKey, TValue>? Merge(TreapNode<TKey, TValue>? left, TreapNode<TKey, TValue>? right)
    {
        if (left == null)
        {
            return right;
        }
        if (right == null)
        {
            return left;
        }
        if (left.Priority > right.Priority)
        {
            left.Right = Merge(left.Right, right);
            left.Right?.Parent = left;
            return left;
        }
        else
        {
            right.Left = Merge(left, right.Left);
            right.Left?.Parent = right;
            return right;
        }
    }
    
    public override void Add(TKey key, TValue value)
    {
        var node = FindNode(key);
        if (node != null) {
            node.Value = value;
            return;
        }
        node = CreateNode(key, value);
        var (left, right) = Split(Root, key);
        left = Merge(left, node);
        Root = Merge(left, right);
        Count++;
        OnNodeAdded(node);
    }

    public override bool Remove(TKey key)
    {
        var (left, right) = Split(Root, key);
        var removed_node = right;
        while (removed_node?.Left != null) {
            removed_node = removed_node.Left;
        }
        bool result = false;
        if (removed_node != null && Comparer.Compare(removed_node.Key, key) == 0) {
            if (removed_node != right) {
                removed_node.Parent?.Left = null;
            } else {
                right = null;
            }
            var mid = removed_node.Right;
            mid?.Parent = null;
            right = Merge(mid, right);
            result = true;
        }
        Root = Merge(left, right);
        Count--;
        return result;
    }

    protected override TreapNode<TKey, TValue> CreateNode(TKey key, TValue value)
    {
        return new TreapNode<TKey, TValue>(key, value);
    }

    protected override void OnNodeAdded(TreapNode<TKey, TValue> newNode)
    {
        return;
    }
    
    protected override void OnNodeRemoved(TreapNode<TKey, TValue>? parent, TreapNode<TKey, TValue>? child)
    {
        return;
    }
    
}