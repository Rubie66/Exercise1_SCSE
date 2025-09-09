using System;
using System.Collections.Generic;

public enum ItemType
{
    Novels,
    Magazine,
    TextBook
}

public abstract class LibraryItem
{
    public int Id { get; }
    public string Title { get; }
    public ItemType Type { get; }
    protected LibraryItem(int id, string title, ItemType type)
    {
        Id = id;
        Title = title;
        Type = type;
    }
    public abstract string GetDetails();
}

public class Novel : LibraryItem
{
    public string Author { get; }

    public Novel(int id, string title, string author) : base(id, title, ItemType.Novels)
    {
        Author = author;
    }

    public override string GetDetails()
    {
        return $"Novel: {Title}, Author: {Author}";
    }
}

public class Magazine : LibraryItem
{
    public int IssueNumber { get; }

    public Magazine(int id, string title, int issueNumber) : base(id, title, ItemType.Magazine)
    {
        IssueNumber = issueNumber;
    }

    public override string GetDetails()
    {
        return $"Magazine: {Title}, Issue: {IssueNumber}";
    }
}

public class TextBook : LibraryItem
{
    public string Publisher { get; }

    public TextBook(int id, string title, string publisher) : base(id, title, ItemType.TextBook)
    {
        Publisher = publisher;
    }

    public override string GetDetails()
    {
        return $"TextBook: {Title}, Publisher: {Publisher}";
    }
}

public class Member
{
    public string Name { get; }
    private List<LibraryItem> borrowedItems;

    public Member(string name)
    {
        Name = name;
        borrowedItems = new List<LibraryItem>();
    }

    public string BorrowItem(LibraryItem item)
    {
        if (borrowedItems.Count >= 3)
        {
            return $"{Name} cannot borrow more than 3 items.";
        }

        borrowedItems.Add(item);
        return $"{Name} successfully borrowed: {item.Title}";
    }

    public string ReturnItem(LibraryItem item)
    {
        if (borrowedItems.Contains(item))
        {
            borrowedItems.Remove(item);
            return $"{Name} successfully returned: {item.Title}";
        }
        else
        {
            return $"{Name} did not borrow this book: {item.Title}";
        }
    }

    public List<LibraryItem> GetBorrowedItems()
    {
        return borrowedItems;
    }
}

public class LibraryManager
{
    private List<LibraryItem> catalog;
    private List<Member> members;

    public LibraryManager()
    {
        catalog = new List<LibraryItem>();
        members = new List<Member>();
    }

    public void AddItem(LibraryItem item)
    {
        catalog.Add(item);
        Console.WriteLine($"Added book: {item.Title}");
    }

    public void RegisterMember(Member member)
    {
        members.Add(member);
        Console.WriteLine($"Registered member: {member.Name}");
    }

    public void ShowCatalog()
    {
        Console.WriteLine("\n------ Library Catalog ------");
        foreach (var item in catalog)
        {
            Console.WriteLine(item.GetDetails());
        }
    }

    public LibraryItem? FindItemById(int id)
    {
        return catalog.Find(item => item.Id == id);
    }

    public Member? FindMemberByName(string name)
    {
        return members.Find(member => member.Name == name);
    }
}

class Program
{
    static void Main(string[] args)
    {
        LibraryManager library = new LibraryManager();
        library.AddItem(new Novel(1, "The Giver", "Lois Lowry"));
        library.AddItem(new Magazine(2, "American Scientist", 268));
        library.AddItem(new TextBook(3, "Operating System Concepts", "Wiley"));
        library.AddItem(new Novel(4, "A Wrinkle In Time", "Madeline L'engle"));
        
        Member alice = new Member("Alice");
        Member bob = new Member("Bob");
        
        library.RegisterMember(alice);
        library.RegisterMember(bob);
        library.ShowCatalog();

        Console.WriteLine("\n------ Alice Borrows Books ------");
        var item1 = library.FindItemById(1);
        if (item1 != null) Console.WriteLine(alice.BorrowItem(item1));
        var item2 = library.FindItemById(2);
        if (item2 != null) Console.WriteLine(alice.BorrowItem(item2));
        var item3 = library.FindItemById(3);
        if (item3 != null) Console.WriteLine(alice.BorrowItem(item3));
        var item4 = library.FindItemById(4);
        if (item4 != null) Console.WriteLine(alice.BorrowItem(item4));

        Console.WriteLine("\n------ Bob Borrows Books ------");
        var bobItem1 = library.FindItemById(1);
        if (bobItem1 != null) Console.WriteLine(bob.BorrowItem(bobItem1));

        Console.WriteLine("\n------ Final Status ------");
        Console.WriteLine($"{alice.Name} borrowed {alice.GetBorrowedItems().Count} books");
        Console.WriteLine($"{bob.Name} borrowed {bob.GetBorrowedItems().Count} books");
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}