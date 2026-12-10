using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class q1_HistoryEntry
{
    public string URL { get; set; }
    public string PageTitle { get; set; }
    public string VisitTime { get; set; }

    public q1_HistoryEntry(string url, string pageTitle, string visitTime)
    {
        URL = url;
        PageTitle = pageTitle;
        VisitTime = visitTime;
    }
    public override string ToString()
    {
        return "URL: " + URL + "\nPage Title: " + PageTitle + "\nVisit Time: " + VisitTime;

    }
}

class q1_ArrayStack
{
    private q1_HistoryEntry[] items;
    private int top;

    public q1_ArrayStack()
    {
        items = new q1_HistoryEntry[11];
        top = -1;
    }

    // Add an entry to the top of the stack 
    public void Push(q1_HistoryEntry entry)
    {
        if (top == items.Length - 1)
        {
            int newCapacity = items.Length * 2; q1_HistoryEntry[] newItems = new q1_HistoryEntry[newCapacity];

            for (int i = 0; i < items.Length; i++)
            {
                newItems[i] = items[i];
            }
            items = newItems;
            Console.WriteLine("Stack resized to " + items.Length + "elements. ");
        }
        top++;
        items[top] = entry;
        Console.WriteLine("Pushed:" + entry.PageTitle);

    }
    // Remove and return the top entry 
    public q1_HistoryEntry Pop()
    {

        if (IsEmpty())
        {
            throw new InvalidOperationException("Cannot pop: the stack is empty.");
        }

        q1_HistoryEntry entry = items[top];
        items[top] = null;
        top--;

        Console.WriteLine("\nPooped history entry:");
        Console.WriteLine(entry);

        return entry;
    }

    // View the top entry without removing it 
    public q1_HistoryEntry Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Cannot Peek: the stack is empty.");
        }
        return items[top];
    }
    //Check Wether the stack is empty 
    public bool IsEmpty()
    {
        return top == -1;
    }

    // Return the number of entries 
    public int Size()
    {
        return top + 1;
    }

}

class q1_Program
{
    static void Main(string[] args)
    {
        q1_ArrayStack history = new q1_ArrayStack();

        // Exactly 12 hardcoded history entries 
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
                new q1_HistoryEntry("https://www.eduvos.com", "Eduvos", "09:20"),
                new q1_HistoryEntry("https://www.w3schools.com", "W3Schools", "09:30"),
                new q1_HistoryEntry("https://learn.microsoft.com", "Microsoft Learn", "09:40")

        }
        ;



        Console.WriteLine("Adding History Entires");
        Console.WriteLine("________________");

        foreach (q1_HistoryEntry entry in entries)

        {
            history.Push(entry);
        }
        Console.WriteLine("\nSTACK OPERATIONS");
        Console.WriteLine("----------------");

        // Demonstrate Size()
        Console.WriteLine("Stack size: " + history.Size());

        // Demonstrate IsEmpty()
        Console.WriteLine("Is stack empty? " + history.IsEmpty());

        // Demonstrate Peek()
        Console.WriteLine("\nTop history entry (Peek):");
        Console.WriteLine(history.Peek());

        // Demonstrate Pop()
        history.Pop();

        // Demonstrate Push() again
        q1_HistoryEntry newEntry = new q1_HistoryEntry(
            "https://www.openai.com",
            "OpenAI", "09:50");

        history.Push(newEntry);

        // Demonstrate Size() after operations
        Console.WriteLine("\nStack size after operations: " + history.Size());

        Console.WriteLine("Is stack empty? " + history.IsEmpty());
    }
}

