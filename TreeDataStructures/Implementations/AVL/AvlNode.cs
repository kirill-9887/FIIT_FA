using TreeDataStructures.Core;

namespace TreeDataStructures.Implementations.AVL;

public class AvlNode<TKey, TValue>(TKey key, TValue value)
    : Node<TKey, TValue, AvlNode<TKey, TValue>>(key, value)
{
    public int Height { get; set; } = 1;

    public int UpdateHeight()
    {
        int left_height = this.Left?.Height ?? 0;
        int right_height = this.Right?.Height ?? 0;
        this.Height = Math.Max(left_height, right_height) + 1;
        return this.Height;
    }

}