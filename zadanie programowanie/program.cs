using System;
using System.Collections.Generic;
public class Book
{
    public string Title { get; }
    public string Author { get; }
    public bool IsAvailable { get; set; }
    public Book(string title, string author)
    {
        Title = title;
        Author = author;
        IsAvailable = true;
    }
    public void DisplayInfo()
    {
        Console.WriteLine(
            $"Książka: \"{Title}\" ({Author}) - {(IsAvailable ? "dostępna" : "wypożyczona")}");
    }
}
public class Member
{
    public string Name { get; }
    public string MemberId { get; }
    public Member(string name, string memberId)
    {
        Name = name;
        MemberId = memberId;
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Czytelnik: {Name}, ID: {MemberId}");
    }
}
public class Loan
{
    public Book Book { get; }
    public Member Member { get; }
    public DateTime LoanDate { get; }
    public DateTime? ReturnDate { get; private set; }
    public Loan(Book book, Member member, DateTime loanDate)
    {
        Book = book;
        Member = member;
        LoanDate = loanDate;
        ReturnDate = null;
    }
    public void MarkReturned(DateTime returnDate)
    {
        ReturnDate = returnDate;
        Book.IsAvailable = true;
    }
    public void DisplayInfo()
    {
        string status = ReturnDate.HasValue ? "zwrócona" : "wypożyczona";
        Console.WriteLine(
            $"Wypożyczenie: \"{Book.Title}\" dla {Member.Name}, " +
            $"data wypożyczenia: {LoanDate:d}, status: {status}");
    }
}
public class Library
{
    public string Name { get; }
    public List<Book> Books { get; } = new List<Book>();
    public List<Member> Members { get; } = new List<Member>();
    public List<Loan> Loans { get; } = new List<Loan>();
    public Library(string name)
    {
        Name = name;
    }
    public void AddBook(Book book) => Books.Add(book);
    public void AddMember(Member member) => Members.Add(member);
    public Loan LoanBook(Book book, Member member)
    {
        if (!book.IsAvailable)
        {
            Console.WriteLine($"Książka \"{book.Title}\" jest już wypożyczona.");
            return null;
        }
        book.IsAvailable = false;
        var loan = new Loan(book, member, DateTime.Today);
        Loans.Add(loan);
        Console.WriteLine($"Wypożyczono książkę \"{book.Title}\" czytelnikowi {member.Name}.");
        return loan;
    }
    public void ReturnBook(Loan loan)
    {
        if (loan.ReturnDate.HasValue)
        {
            Console.WriteLine("To wypożyczenie zostało już wcześniej zwrócone.");
            return;
        }
        loan.MarkReturned(DateTime.Today);
        Console.WriteLine($"Zwrócono książkę \"{loan.Book.Title}\" od {loan.Member.Name}.");
    }
}
class Program
{
    static void Main()
    {
        var lib = new Library("Biblioteka Miejska");
        var book1 = new Book("Pan Tadeusz", "Adam Mickiewicz");
        var book2 = new Book("Lalka", "Bolesław Prus");
        lib.AddBook(book1);
        lib.AddBook(book2);
        var m1 = new Member("Jan Kowalski", "M001");
        var m2 = new Member("Anna Nowak", "M002");
        lib.AddMember(m1);
        lib.AddMember(m2);
        Console.WriteLine("=== Stan początkowy książek ===");
        book1.DisplayInfo();
        book2.DisplayInfo();
        Console.WriteLine("\n=== Wypożyczenie ===");
        var loan1 = lib.LoanBook(book1, m1);
        Console.WriteLine("\n=== Stan po wypożyczeniu ===");
        book1.DisplayInfo();
        book2.DisplayInfo();
        Console.WriteLine("\n=== Ponowna próba wypożyczenia tej samej książki ===");
        lib.LoanBook(book1, m2);
        Console.WriteLine("\n=== Zwrot ===");
        if (loan1 != null)
        {
            lib.ReturnBook(loan1);
        }
        Console.WriteLine("\n=== Stan końcowy książek ===");
        book1.DisplayInfo();
        book2.DisplayInfo();
        Console.WriteLine("\nNaciśnij Enter, aby zakończyć...");
        Console.ReadLine();
    }
} 