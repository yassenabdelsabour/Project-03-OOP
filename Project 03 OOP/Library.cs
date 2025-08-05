using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_03_OOP
{
    internal class Library
    {
        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public string ISBN { get; set; }
            public Book(string title, string author, string isbn)
            {
                this.Title = title;
                this.Author = author;
                this.ISBN = isbn;
            }
            public virtual void DisplayInfo()
            {
                Console.WriteLine($"Title: {Title}, Author: {Author}, ISBN: {ISBN}");
            }
        }
        public class EBook : Book
        {
            public double FileSize { get; set; } // in MB
            public EBook(string title, string author, string isbn, double fileSize)
                : base(title, author, isbn)
            {
                FileSize = fileSize;
            }
            public override void DisplayInfo()
            {
                base.DisplayInfo();
                Console.WriteLine($"File Size: {FileSize} MB");
            }
        }
        public class PrintedBook : Book
        {
            public int PageCount { get; set; }
            public PrintedBook(string title, string author, string isbn, int pageCount)
                : base(title, author, isbn)
            {
                PageCount = pageCount;
            }
            public override void DisplayInfo()
            {
                base.DisplayInfo();
                Console.WriteLine($"Page Count: {PageCount}");
            }
        }
    }
}
