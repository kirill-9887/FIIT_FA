// тут можно что-то тестировать
using TreeDataStructures.Implementations.BST;
using TreeDataStructures.Implementations.AVL;
using TreeDataStructures.Implementations.Treap;

void TestBST()
{
    /*
        A
       / \
      B   C
     / \  /\
    D  E F  G
    */

    var tree = new BinarySearchTree<int, string>();

    tree.Add(4, "A");
    tree.Add(2, "B");
    tree.Add(1, "D");
    tree.Add(3, "E");
    tree.Add(6, "C");
    tree.Add(5, "F");
    tree.Add(7, "G");

    tree.Print();

    foreach (var node in tree)
    {
        Console.Write($"{node.Key}:{node.Value}   ");
    }
    Console.WriteLine();
    using (var enumerator = tree.GetEnumerator())
    {
        while (enumerator.MoveNext())
        {
            var entry = enumerator.Current;
            Console.Write($"{entry.Key}:{entry.Value}   ");
        }
    }
    Console.WriteLine();
    using (var enumerator = tree.TreeEntryGetEnumerator())
    {
        while (enumerator.MoveNext())
        {
            var entry = enumerator.Current;
            Console.Write($"{entry.Key}:{entry.Value}:{entry.Depth} ");
        }
    }
    Console.WriteLine();

    Console.WriteLine("InOrder:");
    foreach (var node in tree.InOrder())
    {
        Console.Write($"{node.Key}:{node.Value}:{node.Depth} ");
    }
    Console.WriteLine();

    Console.WriteLine("PreOrder:");
    foreach (var node in tree.PreOrder())
    {
        Console.Write($"{node.Key}:{node.Value}:{node.Depth} ");
    }
    Console.WriteLine();

    Console.WriteLine("PostOrder:");
    foreach (var node in tree.PostOrder())
    {
        Console.Write($"{node.Key}:{node.Value}:{node.Depth} ");
    }
    Console.WriteLine();

    Console.WriteLine("InOrderReverse:");
    foreach (var node in tree.InOrderReverse())
    {
        Console.Write($"{node.Key}:{node.Value}:{node.Depth} ");
    }
    Console.WriteLine();

    Console.WriteLine("PreOrderReverse:");
    foreach (var node in tree.PreOrderReverse())
    {
        Console.Write($"{node.Key}:{node.Value}:{node.Depth} ");
    }
    Console.WriteLine();

    Console.WriteLine("PostOrderReverse:");
    foreach (var node in tree.PostOrderReverse())
    {
        Console.Write($"{node.Key}:{node.Value}:{node.Depth} ");
    }
    Console.WriteLine();

    tree.Remove(2);

    foreach (var node in tree)
    {
        Console.Write($"{node.Key}:{node.Value}   ");
    }
    Console.WriteLine();

    tree.Remove(4);

    foreach (var node in tree)
    {
        Console.Write($"{node.Key}:{node.Value}   ");
    }
    Console.WriteLine();
}

void TestAVL()
{
    var tree = new AvlTree<int, string>();
    tree.Add(1, "A");
    tree.Add(2, "B");
    tree.Add(3, "D");
    tree.Add(4, "E");
    tree.Add(5, "C");
    tree.Add(6, "F");
    tree.Add(7, "G");
    tree.Print();
}

void TestTreap()
{
    var tree = new Treap<int, int>();
    for (int i = 0; i < 100; ++i)
    {
        tree.Add(i, i);
    }
    tree.Print();
    Console.WriteLine();
    for (int i = 0; i < 99; ++i)
    {
        tree.Remove(i);
    }
    tree.Print();
}

// TestBST();
// TestAVL();
TestTreap();
