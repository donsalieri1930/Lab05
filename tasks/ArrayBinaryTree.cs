using System.Collections;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Security;

namespace tasks;

/// <summary>
/// Interface for an array-based binary tree.
/// </summary>
public interface IArrayBinaryTree<T> : IEnumerable<T>
{
    /// <summary>
    /// Gets the number of nodes in the tree.
    /// </summary>
    int Count { get; }

    /// <summary>
    /// Gets the index of the root.
    /// </summary>
    int RootIndex { get; }

    /// <summary>
    /// Sets the value of the root node.
    /// </summary>
    void SetRoot(T value);

    /// <summary>
    /// Returns the indices of the left and right children for a given parent.
    /// </summary>
    (int leftIndex, int rightIndex) GetChildrenIndices(int parentIndex);

    /// <summary>
    /// Sets the value of the left child of a given parent.
    /// </summary>
    void SetLeftChild(int parentIndex, T value);

    /// <summary>
    /// Sets the value of the right child of a given parent.
    /// </summary>
    void SetRightChild(int parentIndex, T value);

    /// <summary>
    /// Gets the node at the specified index.
    /// </summary>
    T this[int index] { get; }

    /// <summary>
    /// Checks if a node at the specified index exists.
    /// </summary>
    bool Exists(int index);

    /// <summary>
    /// Clears all nodes from the tree.
    /// </summary>
    void Clear();
}

/// <summary>
/// An implementation of a binary tree based on an array.
/// Indices are calculated as:
/// - Left Child: 2 * i + 1
/// - Right Child: 2 * i + 2
/// - Parent: (i - 1) / 2
/// </summary>
public class ArrayBinaryTree<T> : IArrayBinaryTree<T>
{
    private T[] nodes;
    private bool[] nodeExists;

    private const int DefaultInitialCapacity = 16;

    public ArrayBinaryTree(int initialCapacity = DefaultInitialCapacity)
    {
        if (initialCapacity < 1)
            initialCapacity = DefaultInitialCapacity;
        nodes = new T[initialCapacity];
        nodeExists = new bool[initialCapacity];
    }

    public T this[int index]
    {
        get
        {
            if (Exists(index))
                return nodes[index];
            throw new ArgumentOutOfRangeException("index");
        }
    }

    public int Count { get; set; } = 0;

    public int RootIndex { get; set; } = 0;

    public void Clear()
    {
        Count = 0;
        for (int i = 0; i < nodeExists.Length; i++)
        {
            nodeExists[i] = false;
        }
    }

    public bool Exists(int index)
    {
        return (index >= 0 && index < nodeExists.Length && nodeExists[index]);
    }

    public (int leftIndex, int rightIndex) GetChildrenIndices(int parentIndex)
    {
        if (parentIndex < RootIndex)
            throw new ArgumentOutOfRangeException("parentIndex");
        int leftIndex = 2 * parentIndex + 1;
        int rightIndex = 2 * parentIndex + 2;
        return (leftIndex, rightIndex);
    }

    public IEnumerator<T> GetEnumerator()
    {
        if (!Exists(RootIndex))
        {
            yield break;
        }
        foreach (var gen in Walk(RootIndex))
        {
            yield return gen;
        }
    }

    private IEnumerable<T> Walk(int parentIndex)
    {
        if (!Exists(parentIndex))
        {
            yield break;
        }

        (int leftIndex, int rightIndex) = GetChildrenIndices(parentIndex);
        foreach (var gen in Walk(leftIndex))
        {
            yield return gen;
        }
        yield return nodes[parentIndex];
        foreach (var gen in Walk(rightIndex))
        {
            yield return gen;
        }
    }

    public void SetLeftChild(int parentIndex, T value)
    {
        if (!Exists(parentIndex))
            throw new ArgumentOutOfRangeException("parentIndex");
        int newIndex = 2 * parentIndex + 1;
        if (newIndex >= nodes.Length)
        {
            // zmiana rozmiaru tablicy
            Array.Resize(ref nodes, nodes.Length * 2);
            Array.Resize(ref nodeExists, nodeExists.Length * 2);
        }
        nodes[newIndex] = value;
        if (!nodeExists[newIndex])
        {
            nodeExists[newIndex] = true;
            Count += 1;
        }
    }

    public void SetRightChild(int parentIndex, T value)
    {
        if (!Exists(parentIndex))
            throw new ArgumentOutOfRangeException("parentIndex");
        int newIndex = 2 * parentIndex + 2;
        if (newIndex >= nodes.Length)
        {
            // zmiana rozmiaru tablicy
            Array.Resize(ref nodes, nodes.Length * 2);
            Array.Resize(ref nodeExists, nodeExists.Length * 2);
        }
        nodes[newIndex] = value;
        if (!nodeExists[newIndex])
        {
            nodeExists[newIndex] = true;
            Count += 1;
        }
    }

    public void SetRoot(T value)
    {
        nodes[RootIndex] = value;
        if (!nodeExists[RootIndex])
        {
            nodeExists[RootIndex] = true;
            Count += 1;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
