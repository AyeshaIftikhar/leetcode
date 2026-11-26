// https://leetcode.com/problems/serialize-and-deserialize-binary-tree

using System;
using System.Collections.Generic;
using System.Text;

public class HelloWorld {
    public static void Main(string[] args) {
        // Console.WriteLine ("Try clicking the Run button.");
        TreeNode root = new TreeNode(1);
        root.left = new TreeNode(2);

        root.right = new TreeNode(3);
        root.right.left = new TreeNode(4);
        root.right.right = new TreeNode(5);

        Console.WriteLine("Before serializing & deserializing----");
        PrintTree(root);

        Codec codec = new Codec();
        string serialized = codec.serialize(root);
        Console.WriteLine("After Serialization----");
        Console.WriteLine(serialized);
        TreeNode deserialized = codec.deserialize(serialized);
        Console.WriteLine("After Deserialization----");
        PrintTree(deserialized);
        
    }
    
public static void PrintTree(
    TreeNode root,
    string indent = "",
    bool isLeft = false)
{
    if (root == null)
        return;

    Console.WriteLine(
        indent + (isLeft ? "├── " : "└── ") + root.val
    );

    string nextIndent = indent + (isLeft ? "│   " : "    ");

    if (root.left != null)
        PrintTree(root.left, nextIndent, true);

    if (root.right != null)
        PrintTree(root.right, nextIndent, false);
}

}

public class Codec
{
    // Converts a tree into a string
    public string serialize(TreeNode root)
    {
        if (root == null)
            return "";

        Queue<TreeNode> queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        StringBuilder result = new StringBuilder();

        while (queue.Count > 0)
        {
            TreeNode node = queue.Dequeue();

            if (node == null)
            {
                result.Append("null,");
                continue;
            }

            result.Append(node.val).Append(",");

            queue.Enqueue(node.left);
            queue.Enqueue(node.right);
        }

        return result.ToString().TrimEnd(',');
    }

    // Converts a string back into a tree
    public TreeNode deserialize(string data)
    {
        if (string.IsNullOrEmpty(data))
            return null;

        string[] values = data.Split(',');

        TreeNode root = new TreeNode(int.Parse(values[0]));

        Queue<TreeNode> queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        int index = 1;

        while (queue.Count > 0 && index < values.Length)
        {
            TreeNode current = queue.Dequeue();

            // Left child
            if (index < values.Length &&
                values[index] != "null")
            {
                current.left =
                    new TreeNode(int.Parse(values[index]));

                queue.Enqueue(current.left);
            }

            index++;

            // Right child
            if (index < values.Length &&
                values[index] != "null")
            {
                current.right =
                    new TreeNode(int.Parse(values[index]));

                queue.Enqueue(current.right);
            }

            index++;
        }

        return root;
    }
}


public class TreeNode {
      public int val;
      public TreeNode left;
      public TreeNode right;
      public TreeNode(int x) { val = x; }
  }
