using q2_ITDCA;
using System;

public class q2_BST<T> where T : IComparable<T>
{
    public q2_Node<T> Root { get; set; } // The first node in the tree.

    // Inserts a new history entry into the tree.
    public void Insert(q2_HistoryEntry value)
    {
        // Create a new node and store the history entry inside it.
        q2_Node<T> newNode = new q2_Node<T>();
        newNode.Data = value;

        // if the node is empty, set the new node as the root of the tree.
        if (Root == null)
        {
            Root = newNode;
            return;
        }
        // Starts at the root and traverse the tree to find the correct position for the new node.
        q2_Node<T> current = Root;

        while (true)
        {
            // Compare the new value with the current node's value to determine whether to go left or right.
            if (value.CompareTo(current.Data) < 0)
            {
                if (current.Left == null)
                {
                    current.Left = newNode;
                    newNode.Parent = current;
                    return;
                }
                // Move to the left child and continue the search.
                current = current.Left;
            }
            else if (value.CompareTo(current.Data) > 0)
            {
                if (current.Right == null)
                {
                    current.Right = newNode;
                    newNode.Parent = current;
                    return;
                }
                // Move to the right child and continue the search.
                current = current.Right;
            }
            
            else
            {
                return;
            }
        }
    }

    // Searches for a history entry in the tree based on the URL and returns the URL if found, otherwise returns null.
    public string Search(string url)
    {
        q2_Node<T> current = Root;

        
        while (current != null)
        {
            // Compare the URL with the current node's URL to determine whether to go left or right.
            if (string.Compare(url, current.Data.url) < 0)
            {
                current = current.Left;
            }
            else if (string.Compare(url, current.Data.url) > 0)
            {
                current = current.Right;
            }
            else
            {
                return current.Data.url;
            }
        }
        return default(string);
    }

    // Performs an in-order traversal of the tree and prints the URLs of the history entries in assending order.
    public void InOrder()

    {
        InOrder(Root);
    }

    
    private void InOrder(q2_Node<T> node)
    {
        if (node == null)
        {
            return;
        }   

        if (node.Left != null)
        {
            InOrder(node.Left);
            
        }
        Console.WriteLine(node.Data.url);

        if (node.Right != null)
        {
            InOrder(node.Right);
            
        }
    }

    // Deletes a history entry from the tree based on the URL.
    public void Delete(string url)
    {
        Delete(Root, url);
    }

    private void Delete(q2_Node<T> node, string url)
    {

        
        if (node == null)
        {
            return;
        }
        else if (string.Compare(url, node.Data.url) < 0)
        {
            Delete(node.Left, url);
        }
        else if (string.Compare(url, node.Data.url) > 0)
        {
            Delete(node.Right, url);
        }
        else
        {
            
            if (node.Left == null && node.Right == null)
            {
                // If the node has no children it is removed by replacing it with null in its parent.
                ReplaceInParent(node, null);
               
            }
            else if (node.Right == null)
            {
                // If the node has only a left child, it is replaced by its left child.
                ReplaceInParent(node, node.Left);
                
            }
            // If the node has only a right child, it is replaced by its right child.
            else if (node.Left == null)
            {
                ReplaceInParent(node, node.Right);
                
            }
            
            else
            {
                q2_Node<T> successor = FindMinimumInSubtree(node.Right);
                node.Data = successor.Data;
                Delete(successor, successor.Data.url);
            }
        }

    }

    // Replaces the node with a new node.
    private void ReplaceInParent(q2_Node<T> node, q2_Node<T> newNode)
    {
        if (node.Parent != null)
        {
            if (node.Parent.Left == node)
            {
                node.Parent.Left = newNode;
            }
            else
            {
                node.Parent.Right = newNode;
            }
        }
        else
        {
            Root = newNode;
        }

        if (newNode != null)
        {
            newNode.Parent = node.Parent;
        }
    }

    // Finds the minimum node in a subtree.
    private q2_Node<T> FindMinimumInSubtree(q2_Node<T> node)
    {
        while (node.Left != null)
        {
            node = node.Left;
        }
        return node;
    }

    // Calculates the height of the tree and prints it to the console.
    public void Height()
    {
        int counter = 0;
        int counter2 = 0;
        q2_Node<T> current = Root;

        if (current != null)
        {
            while (current.Left != null)
            {
                counter++;
                current = current.Left;
            }
            while (current.Right != null)
            {
                counter2++;
                current = current.Right;
            }
        }

        int larger;

        // Compare the two counters to determine the height of the tree.
        if (counter > counter2)
        {
            larger = counter + 1;
        }
        else
        {
            // If the right subtree is taller, set the height to the right subtree's height plus one.
            larger = counter2 + 1;
        }
        
        Console.WriteLine("The Height Of Tree Is: " + larger);
    }
}