using System;
using System.Collections.Generic;
using System.IO;

public class TreeNode
{
    public string Name { get; set; }
    public List<TreeNode> Children { get; } = new List<TreeNode>();

    public TreeNode(string name)
    {
        Name = name;
    }
}

public class TreeBuilder
{
    public static TreeNode Build(string[] lines)
    {
        TreeNode root = new TreeNode(lines[0].Trim());
        int lineIndex = 1;

        BuildNode(root, lines, ref lineIndex, 0);

        return root;
    }

    private static void BuildNode(TreeNode parent, string[] lines, ref int lineIndex, int depth)
    {
        while (lineIndex < lines.Length)
        {
            string line = lines[lineIndex].Trim();

            if (line == "END")
            {
                lineIndex++;
                return;
            }

            if (line.StartsWith("BEGIN "))
            {
                string name = line.Substring(6);
                TreeNode child = new TreeNode(name);
                parent.Children.Add(child);

                lineIndex++;
                BuildNode(child, lines, ref lineIndex, depth + 1);
            }
            else
            {
                lineIndex++;
            }
        }
    }

    public static void PrintTree(TreeNode node, string indent = "")
    {
        Console.WriteLine(indent + node.Name);

        for (int i = 0; i < node.Children.Count; i++)
        {
            bool isLast = (i == node.Children.Count - 1);
            string prefix = indent + (isLast ? "└─" : "├─");
            string newIndent = indent + (isLast ? "  " : "│ ");

            PrintTreeWithPrefix(node.Children[i], prefix, newIndent);
        }
    }

    private static void PrintTreeWithPrefix(TreeNode node, string prefix, string indent)
    {
        Console.WriteLine(prefix + node.Name);

        for (int i = 0; i < node.Children.Count; i++)
        {
            bool isLast = (i == node.Children.Count - 1);
            string nextPrefix = indent + (isLast ? "└─" : "├─");
            string nextIndent = indent + (isLast ? "  " : "│ ");

            PrintTreeWithPrefix(node.Children[i], nextPrefix, nextIndent);
        }
    }
}

internal class Program
{
    private static void Main()
    {
        if (!File.Exists("tree.txt"))
        {
            Console.WriteLine("Файл tree.txt не найден!");
            return;
        }

        string[] lines = File.ReadAllLines("tree.txt");
        TreeNode tree = TreeBuilder.Build(lines);

        TreeBuilder.PrintTree(tree);

        Console.ReadLine();
    }
}