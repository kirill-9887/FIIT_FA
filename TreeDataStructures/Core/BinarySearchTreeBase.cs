using System.Collections;
using System.Diagnostics.CodeAnalysis;
using TreeDataStructures.Interfaces;

namespace TreeDataStructures.Core;

public abstract class BinarySearchTreeBase<TKey, TValue, TNode>(IComparer<TKey>? comparer = null) 
    : ITree<TKey, TValue>
    where TNode : Node<TKey, TValue, TNode>
{
    protected TNode? Root;
    public IComparer<TKey> Comparer { get; protected set; } = comparer ?? Comparer<TKey>.Default; // use it to compare Keys

    public int Count { get; protected set; }
    
    public bool IsReadOnly => false;

    public ICollection<TKey> Keys
    {
        get
        {
            List<TKey> keys = new List<TKey>();
            foreach (var node in InOrder())
            {
                keys.Add(node.Key);
            }
            return keys;
        }
    }
    public ICollection<TValue> Values
    {
        get
        {
            List<TValue> values = new List<TValue>();
            foreach (var node in InOrder())
            {
                values.Add(node.Value);
            }
            return values;
        }
    }
    
    
    public virtual void Add(TKey key, TValue value)
    {
        // "Implement standard BST add logic using <CreateNode(key, value)> and OnNodeAdded(newNode)"
        TNode new_node = CreateNode(key, value);
        TNode? x = Root;
        while (x != null)
        {
            if (Comparer.Compare(new_node.Key, x.Key) > 0)
            {
                if (x.Right != null)
                {
                    x = x.Right;
                }
                else
                {
                    new_node.Parent = x;
                    x.Right = new_node;
                    this.Count++;
                    break;
                }
            }
            else if (Comparer.Compare(new_node.Key, x.Key) < 0)
            {
                if (x.Left != null)
                {
                    x = x.Left;
                }
                else
                {
                    new_node.Parent = x;
                    x.Left = new_node;
                    this.Count++;
                    break;
                }
            }
            else
            {
                Transplant(x, new_node);
                new_node.Left = x.Left;
                if (new_node.Left != null)
                {
                    new_node.Left.Parent = new_node;
                }
                new_node.Right = x.Right;
                if (new_node.Right != null)
                {
                    new_node.Right.Parent = new_node;
                }
                break;
            }
        }
        if (x == null)
        {
            Root = new_node;
            this.Count = 1;
        }
        OnNodeAdded(new_node);
    }

    
    public virtual bool Remove(TKey key)
    {
        TNode? node = FindNode(key);
        if (node == null) { return false; }

        RemoveNode(node);
        this.Count--;
        if (Count == 0) {
            Root = null;
        }
        return true;
    }
    
    
    protected virtual void RemoveNode(TNode node)
    {
        // "Implement standard BST delete logic using Transplant helper"
        TNode? parent = node.Parent;
        TNode? new_child = null;
        if (node.Left == null)
        {
            new_child = node.Right;
            Transplant(node, new_child);
        }
        else if (node.Right == null)
        {
            new_child = node.Left;
            Transplant(node, new_child);
        }
        else
        {
            new_child = node.Right;
            while (new_child.Left != null)
            {
                new_child = new_child.Left;
            }
            Transplant(new_child, new_child.Right);
            Transplant(node, new_child);
            new_child.Right = node.Right;
            if (new_child.Right != null)
            {
                new_child.Right.Parent = new_child;
            }
            new_child.Left = node.Left;
            new_child.Left.Parent = new_child;
        }
        node.Parent = node.Left = node.Right = null;
        OnNodeRemoved(parent, new_child);
    }

    public virtual bool ContainsKey(TKey key) => FindNode(key) != null;
    
    public virtual bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        TNode? node = FindNode(key);
        if (node != null)
        {
            value = node.Value;
            return true;
        }
        value = default;
        return false;
    }

    public TValue this[TKey key]
    {
        get => TryGetValue(key, out TValue? val) ? val : throw new KeyNotFoundException();
        set => Add(key, value);
    }

    
    #region Hooks
    
    /// <summary>
    /// Вызывается после успешной вставки
    /// </summary>
    /// <param name="newNode">Узел, который встал на место</param>
    protected virtual void OnNodeAdded(TNode newNode) { }
    
    /// <summary>
    /// Вызывается после удаления. 
    /// </summary>
    /// <param name="parent">Узел, чей ребенок изменился</param>
    /// <param name="child">Узел, который встал на место удаленного</param>
    protected virtual void OnNodeRemoved(TNode? parent, TNode? child) { }
    
    #endregion
    
    
    #region Helpers
    protected abstract TNode CreateNode(TKey key, TValue value);
    
    
    protected TNode? FindNode(TKey key)
    {
        TNode? current = Root;
        while (current != null)
        {
            int cmp = Comparer.Compare(key, current.Key);
            if (cmp == 0) { return current; }
            current = cmp < 0 ? current.Left : current.Right;
        }
        return null;
    }

    protected void RotateLeft(TNode x)
    {
        TNode y = x.Right;
        x.Right = y.Left;
        y.Left = x;

        if (x.Right != null) { x.Right.Parent = x; }
        if (x.Parent == null)
        {
            Root = y;
        }
        else
        {
            if (x.IsLeftChild) x.Parent.Left = y; else x.Parent.Right = y;
        }
        y.Parent = x.Parent;
        x.Parent = y;
    }

    protected void RotateRight(TNode y)
    {
        TNode x = y.Left;
        y.Left = x.Right;
        x.Right = y;

        if (y.Left != null) { y.Left.Parent = y; }
        if (y.Parent == null)
        {
            Root = x;
        }
        else
        {
            if(y.IsRightChild) y.Parent.Right = x; else y.Parent.Left = x;
        }
        x.Parent = y.Parent;
        y.Parent = x;
    }
    
    protected void RotateBigLeft(TNode x)
    {
        RotateRight(x.Right);
        RotateLeft(x);
    }
    
    protected void RotateBigRight(TNode y)
    {
        RotateLeft(y.Left);
        RotateRight(y);
    }
    
    protected void RotateDoubleLeft(TNode x)
    {
        throw new NotImplementedException();
    }
    
    protected void RotateDoubleRight(TNode y)
    {
        throw new NotImplementedException();
    }
    
    protected void Transplant(TNode u, TNode? v)
    {
        if (u.Parent == null)
        {
            Root = v;
        }
        else if (u.IsLeftChild)
        {
            u.Parent.Left = v;
        }
        else
        {
            u.Parent.Right = v;
        }
        v?.Parent = u.Parent;
    }
    #endregion
    
    public IEnumerable<TreeEntry<TKey, TValue>>  InOrder() => InOrderTraversal(Root);
    
    private IEnumerable<TreeEntry<TKey, TValue>>  InOrderTraversal(TNode? node, int depth = 0)
    {
        if (node == null) {  yield break; }
        foreach (var entry in InOrderTraversal(node.Left, depth + 1)) { yield return entry; }
        yield return new TreeEntry<TKey, TValue>(node.Key, node.Value, depth);
        foreach (var entry in InOrderTraversal(node.Right, depth + 1)) { yield return entry; }
    }
    
    public IEnumerable<TreeEntry<TKey, TValue>>  PreOrder() => PreOrderTraversal(Root);

    private IEnumerable<TreeEntry<TKey, TValue>>  PreOrderTraversal(TNode? node, int depth = 0)
    {
        if (node == null) {  yield break; }
        yield return new TreeEntry<TKey, TValue>(node.Key, node.Value, depth);
        foreach (var entry in PreOrderTraversal(node.Left, depth + 1)) { yield return entry; }
        foreach (var entry in PreOrderTraversal(node.Right, depth + 1)) { yield return entry; }
    }

    public IEnumerable<TreeEntry<TKey, TValue>>  PostOrder() => PostOrderTraversal(Root);

    private IEnumerable<TreeEntry<TKey, TValue>>  PostOrderTraversal(TNode? node, int depth = 0)
    {
        if (node == null) {  yield break; }
        foreach (var entry in PostOrderTraversal(node.Left, depth + 1)) { yield return entry; }
        foreach (var entry in PostOrderTraversal(node.Right, depth + 1)) { yield return entry; }
        yield return new TreeEntry<TKey, TValue>(node.Key, node.Value, depth);
    }

    public IEnumerable<TreeEntry<TKey, TValue>>  InOrderReverse() => InOrderReverseTraversal(Root);
    
    private IEnumerable<TreeEntry<TKey, TValue>>  InOrderReverseTraversal(TNode? node, int depth = 0)
    {
        if (node == null) {  yield break; }
        foreach (var entry in InOrderReverseTraversal(node.Right, depth + 1)) { yield return entry; }
        yield return new TreeEntry<TKey, TValue>(node.Key, node.Value, depth);
        foreach (var entry in InOrderReverseTraversal(node.Left, depth + 1)) { yield return entry; }
    }

    public IEnumerable<TreeEntry<TKey, TValue>>  PreOrderReverse() => PreOrderReverseTraversal(Root);

    private IEnumerable<TreeEntry<TKey, TValue>>  PreOrderReverseTraversal(TNode? node, int depth = 0)
    {
        if (node == null) {  yield break; }
        foreach (var entry in PreOrderReverseTraversal(node.Right, depth + 1)) { yield return entry; }
        foreach (var entry in PreOrderReverseTraversal(node.Left, depth + 1)) { yield return entry; }
        yield return new TreeEntry<TKey, TValue>(node.Key, node.Value, depth);
    }

    public IEnumerable<TreeEntry<TKey, TValue>>  PostOrderReverse() => PostOrderReverseTraversal(Root);

    private IEnumerable<TreeEntry<TKey, TValue>>  PostOrderReverseTraversal(TNode? node, int depth = 0)
    {
        if (node == null) {  yield break; }
        yield return new TreeEntry<TKey, TValue>(node.Key, node.Value, depth);
        foreach (var entry in PostOrderReverseTraversal(node.Right, depth + 1)) { yield return entry; }
        foreach (var entry in PostOrderReverseTraversal(node.Left, depth + 1)) { yield return entry; }
    }
    
    /// <summary>
    /// Внутренний класс-итератор. 
    /// Реализует паттерн Iterator вручную, без yield return (ban).
    /// </summary>
    private struct TreeIterator : 
        IEnumerable<TreeEntry<TKey, TValue>>,
        IEnumerator<TreeEntry<TKey, TValue>>
    {
        // probably add something here
        private readonly TraversalStrategy _strategy; // or make it template parameter?
        private readonly TNode? _root;
        private TNode? _node;
        private int _depth;
        private Stack<(TNode node, bool visited, int depth)>? _stack;
        private bool _stack_init;
        
        public TreeIterator(TNode? root, TraversalStrategy strategy)
        {
            _strategy = strategy;
            _root = root;
            _stack = new Stack<(TNode node, bool visited, int depth)>();
            _node = null;
            _stack_init = false;
        }

        public IEnumerator<TreeEntry<TKey, TValue>> GetEnumerator() => this;
        IEnumerator IEnumerable.GetEnumerator() => this;
        
        public TreeEntry<TKey, TValue> Current => new TreeEntry<TKey, TValue>(_node.Key, _node.Value, _depth);
        object IEnumerator.Current => Current;
        
        public bool MoveNext()
        {
            if (!_stack_init)
            {
                _stack_init = true;
                if (_root != null)
                {
                    _stack.Push((_root, false, 0));
                }
            }
            if (_strategy == TraversalStrategy.InOrder)
            {
                return MoveNextInOrder();
            }
            if (_strategy == TraversalStrategy.PreOrder)
            {
                return MoveNextPreOrder();
            }
            if (_strategy == TraversalStrategy.PostOrder)
            {
                return MoveNextPostOrder();
            }
            if (_strategy == TraversalStrategy.InOrderReverse)
            {
                return MoveNextInOrderReverse();
            }
            if (_strategy == TraversalStrategy.PreOrderReverse)
            {
                return MoveNextPreOrderReverse();
            }
            if (_strategy == TraversalStrategy.PostOrderReverse)
            {
                return MoveNextPostOrderReverse();
            }
            return false;
        }

        private bool MoveNextInOrder()
        {
            while (_stack.Count > 0)
            {
                (_node, var visited, _depth) = _stack.Pop();
                if (visited)
                {
                    return true;
                }
                if (_node.Right != null)
                {
                    _stack.Push((_node.Right, false, _depth + 1));
                }
                _stack.Push((_node, true, _depth));
                if (_node.Left != null)
                {
                    _stack.Push((_node.Left, false, _depth + 1));
                }
            }
            return false;
        }
        
        private bool MoveNextPreOrder()
        {
            if (_stack.Count > 0)
            {
                (_node, var visited, _depth) = _stack.Pop();
                if (_node.Right != null)
                {
                    _stack.Push((_node.Right, default, _depth + 1));
                }
                if (_node.Left != null)
                {
                    _stack.Push((_node.Left, default, _depth + 1));
                }
                return true;
            }
            return false;
        }

        private bool MoveNextPostOrder()
        {
            while (_stack.Count > 0)
            {
                (_node, var visited, _depth) = _stack.Pop();
                if (visited) {
                    return true;
                }
                _stack.Push((_node, true, _depth));
                if (_node.Right != null)
                {
                    _stack.Push((_node.Right, false, _depth + 1));
                }
                if (_node.Left != null)
                {
                    _stack.Push((_node.Left, false, _depth + 1));
                }
            }
            return false;
        }

        private bool MoveNextInOrderReverse()
        {
            while (_stack.Count > 0)
            {
                (_node, var visited, _depth) = _stack.Pop();
                if (visited)
                {
                    return true;
                }
                if (_node.Left != null)
                {
                    _stack.Push((_node.Left, false, _depth + 1));
                }
                _stack.Push((_node, true, _depth));
                if (_node.Right != null)
                {
                    _stack.Push((_node.Right, false, _depth + 1));
                }
            }
            return false;
        }
        
        private bool MoveNextPreOrderReverse()
        {
            while (_stack.Count > 0)
            {
                (_node, var visited, _depth) = _stack.Pop();
                if (visited) {
                    return true;
                }
                _stack.Push((_node, true, _depth));
                if (_node.Left != null)
                {
                    _stack.Push((_node.Left, false, _depth + 1));
                }
                if (_node.Right != null)
                {
                    _stack.Push((_node.Right, false, _depth + 1));
                }
            }
            return false;
        }

        private bool MoveNextPostOrderReverse()
        {
            if (_stack.Count > 0)
            {
                (_node, var visited, _depth) = _stack.Pop();
                if (_node.Left != null)
                {
                    _stack.Push((_node.Left, default, _depth + 1));
                }
                if (_node.Right != null)
                {
                    _stack.Push((_node.Right, default, _depth + 1));
                }
                return true;
            }
            return false;
        }

        public void Reset()
        {
            _stack.Clear();
            _stack_init = false;
            _node = null;
        }

        public void Dispose()
        {
            _stack.Clear();
            _stack = null;
            _node = null;
        }
    }
    
    private enum TraversalStrategy { InOrder, PreOrder, PostOrder, InOrderReverse, PreOrderReverse, PostOrderReverse }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        foreach (var entry in new TreeIterator(this.Root, TraversalStrategy.InOrder))
        {
            yield return new KeyValuePair<TKey, TValue>(entry.Key, entry.Value);
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // For testing
    public IEnumerator<TreeEntry<TKey, TValue>> TreeEntryGetEnumerator()
    {
        return new TreeIterator(this.Root, TraversalStrategy.InOrderReverse);
    }

    public void Add(KeyValuePair<TKey, TValue> item) => Add(item.Key, item.Value);
    public void Clear() { Root = null; Count = 0; }
    public bool Contains(KeyValuePair<TKey, TValue> item) => ContainsKey(item.Key);
    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
        if (array == null) throw new ArgumentNullException();
        if (arrayIndex < 0 || arrayIndex + Count > array.Length) throw new ArgumentOutOfRangeException();
        using (var enumerator = GetEnumerator())
        {
            while (enumerator.MoveNext())
            {
                array[arrayIndex++] = enumerator.Current;
            }
        }
    }
    public bool Remove(KeyValuePair<TKey, TValue> item) => Remove(item.Key);

    public void Print()
    {
        PrintRecursive(Root, 0);
    }

    private void PrintRecursive(TNode? node, int level)
    {
        if (node == null)
        {
            return;
        }
        PrintRecursive(node.Right, level + 1);
        string indent = new string(' ', level * 4);
        Console.WriteLine($"{indent}{node.Key}:{node.Value}");
        PrintRecursive(node.Left, level + 1);
    }
}