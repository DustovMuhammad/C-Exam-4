using System;
using System.Security.Cryptography.X509Certificates;

namespace Exam;

public class Library
{
    List<Book> books = new ();
    public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void DisplayBook()
    {
        
    }
    public void UpdateBook()
    {
        
    }
    public void DeleteBook(Book book)
    {
        books.Remove(book);
    }
    public void SearchByTitle()
    {
        
    }
    public void SearchByAuthor()
    {
        foreach(var item in books)
        {
            
        }
    }
}
