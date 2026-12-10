using System;

class q1_HistoryEntry
{
    public string URL;
    public string Title;
    public string Time;

    public q1_HistoryEntry(string url, string title, string time)
    {
        URL = url;
        Title = title;
        Time = time;
    }

    public override string ToString()
    {
        return URL + " | " + Title + " | " + Time;
    }
}

class q2_BSTNode
{
    public q1_HistoryEntry Entry;
    public q2_BSTNode Left;
    public q2_BSTNode Right;

    public q2_BSTNode(q1_HistoryEntry entry)
    {
        Entry = entry;
        Left = null;
        Right = null;
    }
}

class q2_BinarySearchTree
{
    private q2_BSTNode root;

    public q2_BinarySearchTree()
    {
        root = null;
    }

    public void Insert(q1_HistoryEntry entry)
    {
        root = InsertNode(root, entry);
    }

    private q2_BSTNode InsertNode(q2_BSTNode node, q1_HistoryEntry entry)
    {
        if (node == null)
        {
            return new q2_BSTNode(entry);
        }

        int result = string.Compare(entry.URL, node.Entry.URL, StringComparison.OrdinalIgnoreCase);

        if (result < 0)
        {
            node.Left = InsertNode(node.Left, entry);
        }
        else if (result > 0)
        {
            node.Right = InsertNode(node.Right, entry);
        }
        else
        {
            Console.WriteLine("URL already exists: " + entry.URL);
        }
        return node;
    }

    public q1_HistoryEntry Search(string url)
    {
        q2_BSTNode current = root;

        while (current != null)
        {
            int result = string.Compare(url, current.Entry.URL, StringComparison.OrdinalIgnoreCase);

            if (result == 0)
            {
                Console.WriteLine("\nEntry found:");
                Console.WriteLine(current.Entry);
                return current.Entry;
            }
            else if (result < 0)
            {
                current = current.Left;
            }
            else
            {
                current = current.Right;
            }
        }
        Console.WriteLine("\nEntry not found for the URL: " + url);
        return null;
    }

    public void Delete(string url)
    {
        bool found = ContainsURL(root, url);

        if (!found)
        {
            Console.WriteLine("\nCannot delete. URL not found: " + url);
            return;
        }
        root = DeleteNode(root, url);

        Console.WriteLine("\nDeleted URL: " + url);
    }

    private bool ContainsURL(q2_BSTNode node, string url)
    {
        if (node == null)
        {
            return false;
        }
        int result = string.Compare(url, node.Entry.URL, StringComparison.OrdinalIgnoreCase);
        if (result == 0)
        {
            return true;
        }
        else if (result < 0)
        {
            return ContainsURL(node.Left, url);
        }
        else
        {
            return ContainsURL(node.Right, url);
        }
    }

    private q2_BSTNode DeleteNode(q2_BSTNode node, string url)
    {
        if (node == null)
        {
            return null;
        }
        int result = string.Compare(url, node.Entry.URL, StringComparison.OrdinalIgnoreCase);

        if (result < 0)
        {
            node.Left = DeleteNode(node.Left, url);
        }
        else if (result > 0)
        {
            node.Right = DeleteNode(node.Right, url);
        }
        else
        {
            if (node.Left == null && node.Right == null)
            {
                return null;
            }
            if (node.Left == null)
            {
                return node.Right;
            }
            if (node.Right == null)
            {
                return node.Left;
            }
            q2_BSTNode successor = FindMinimum(node.Right);
            node.Entry = successor.Entry;
            node.Right = DeleteMinimum(node.Right);
        }
        return node;
    }

    private q2_BSTNode FindMinimum(q2_BSTNode node)
    {
        while (node.Left != null)
        {
            node = node.Left;
        }
        return node;
    }

    private q2_BSTNode DeleteMinimum(q2_BSTNode node)
    {
        if (node.Left == null)
        {
            return node.Right;
        }
        node.Left = DeleteMinimum(node.Left);
        return node;
    }

    public void InOrder()
    {
        Console.WriteLine("\nBrowsing history in alphabetical order: ");
        InOrderTraversal(root);
    }

    private void InOrderTraversal(q2_BSTNode node)
    {
        if (node != null)
        {
            InOrderTraversal(node.Left);
            Console.WriteLine(node.Entry);
            Console.WriteLine("-------------------");
            InOrderTraversal(node.Right);
        }
    }

    public int Height()
    {
        return CalculateHeight(root);
    }

    private int CalculateHeight(q2_BSTNode node)
    {
        if (node == null)
        {
            return 0;
        }
        int leftHeight = CalculateHeight(node.Left);
        int rightHeight = CalculateHeight(node.Right);

        return 1 + Math.Max(leftHeight, rightHeight);
    }
}

class q2_Program
{
    static void Main(string[] args)
    {
        q2_BinarySearchTree historyTree = new q2_BinarySearchTree();

        q1_HistoryEntry[] entries =
        {
            new q1_HistoryEntry("https://www.google.com", "Google Search", "08:00"),
            new q1_HistoryEntry("https://www.github.com", "GitHub", "08:05"),
            new q1_HistoryEntry("https://stackoverflow.com", "Stack Overflow", "08:12"),
            new q1_HistoryEntry("https://docs.microsoft.com", "Microsoft Docs", "08:20"),
            new q1_HistoryEntry("https://www.youtube.com", "YouTube", "08:30"),
            new q1_HistoryEntry("https://www.wikipedia.org", "Wikipedia", "08:40"),
            new q1_HistoryEntry("https://www.amazon.com", "Amazon", "08:50"),
            new q1_HistoryEntry("https://www.microsoft.com", "Microsoft", "09:00"),
            new q1_HistoryEntry("https://www.bbc.com", "BBC News", "09:10"),
            new q1_HistoryEntry("https://www.eduvos.com", "Eduvos", "09:20")
        };

        Console.WriteLine("INSERTING HISTORY ENTRIES");

        foreach (q1_HistoryEntry entry in entries)
        {
            historyTree.Insert(entry);
        }

        Console.WriteLine("\nSEARCH OPERATION");
        historyTree.Search("https://www.github.com");
        historyTree.Search("https://www.example.com");

        Console.WriteLine("\nINORDER OPERATION");
        historyTree.InOrder();

        Console.WriteLine("\nHEIGHT OF TREE: " + historyTree.Height());

        Console.WriteLine("\nDELETE OPERATION");
        historyTree.Delete("https://www.github.com");

        historyTree.InOrder();

        Console.WriteLine("\nHEIGHT AFTER DELETION: " + historyTree.Height());

        Console.ReadLine();
    }
}