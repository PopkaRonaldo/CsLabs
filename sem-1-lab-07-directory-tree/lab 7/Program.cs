using System;
using System.Collections.Generic;
using System.IO;

public class Folder
{
    public string Name;
    public List<Folder> Children = new List<Folder>();

    public Folder(string name)
    {
        Name = name;
    }
}

public static class TreeBuilder
{
    public static Folder Build(string[] lines)
    {
        Folder root = new Folder(lines[0].Trim());
        int lineIndex = 1;
        Program.ReadChildren(lines, ref lineIndex, root);
        return root;
    }
}

public class Program
{
    private static void Main()
    {
        string[] lines = File.ReadAllLines("tree.txt");
        Folder root = TreeBuilder.Build(lines);

        Console.WriteLine($"{root.Name} ({root.Children.Count})");
        PrintChildren(root, "");
    }

    public static void ReadChildren(string[] lines, ref int lineIndex, Folder parent)
    {
        while (lineIndex < lines.Length)
        {
            string line = lines[lineIndex].Trim();
            lineIndex++;

            if (line == "")
            {
                continue;
            }

            if (line == "END")
            {
                return;
            }

            if (line.StartsWith("BEGIN "))
            {
                string folderName = line.Substring(6).Trim();
                Folder child = new Folder(folderName);
                parent.Children.Add(child);

                ReadChildren(lines, ref lineIndex, child);
            }
        }
    }

    private static void PrintChildren(Folder parent, string indent)
    {
        for (int i = 0; i < parent.Children.Count; i++)
        {
            Folder child = parent.Children[i];
            bool isLast = (i == parent.Children.Count - 1);

            string branch = isLast ? "└─" : "├─";
            string nextIndent = indent + (isLast ? "  " : "│ ");

            Console.WriteLine($"{indent}{branch}{child.Name} ({child.Children.Count})");

            PrintChildren(child, nextIndent);
        }
    }
}
