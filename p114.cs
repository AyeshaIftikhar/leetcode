// Online C# compiler (editor) for free
// Write and run C# online using this editor.

using System;

public class HelloWorld {
    public static void Main(string[] args) {
        // Console.WriteLine ("Try clicking the Run button.");
    TreeNode root = new TreeNode(1);
    root.left = new TreeNode(2);
    root.left.left = new TreeNode(3);
    root.left.right = new TreeNode(4);

    root.right = new TreeNode(5);
    root.right.right = new TreeNode(6);

    Solution solution = new Solution();
    Console.WriteLine("Before Flattening");
    solution.printTree(root);
    solution.Flatten(root);
    Console.WriteLine("After Flattening");
    solution.printTree(root);
        
    }
}



 public class TreeNode {
     public int val;
     public TreeNode left;
     public TreeNode right;
    public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
         this.val = val;
         this.left = left;
         this.right = right;
      }
 }


public class Solution
{


    public void printTree(TreeNode? root)
{
    if (root == null)
    {
        Console.WriteLine("(empty tree)");
        return;
    }

    Console.WriteLine(root.val);
    PrintChildren(root, "");
}

private void PrintChildren(TreeNode node, string indent)
{
    if (node.left != null)
        PrintBranch(node.left, indent, "L", node.right == null);

    if (node.right != null)
        PrintBranch(node.right, indent, "R", true);
}

private void PrintBranch(TreeNode node, string indent, string side, bool isLast)
{
    string branch = isLast ? "└── " : "├── ";
    Console.WriteLine($"{indent}{branch}{side}: {node.val}");

    PrintChildren(node, indent + (isLast ? "    " : "│   "));
}
    private TreeNode prev;
    public void Flatten(TreeNode root)
    {
        prev = null;
        FlattenReverse(root);
    }

    private void FlattenReverse(TreeNode root)
    {
        if (root == null)
            return;

        // Visit right subtree first
        FlattenReverse(root.right);

        // Then visit left subtree
        FlattenReverse(root.left);

        // Connect current node to previous node via right nodes
        // root.right = prev;
        // root.left = null;

        root.left= prev;
        root.right = null;

        // Update previous node
        prev = root;
    }
}


