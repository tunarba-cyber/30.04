using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace _30._04
{
    internal class BookLibrary
    {
        
        Book[] _books = new Book[0];

        public void AddBook(Book book)
        {
            Array.Resize(ref _books, _books.Length + 1);
            _books[_books.Length - 1] = book;
        }
        public void ShowAll(Book book)
        {
            foreach (Book book2 in _books)
            {
                book2.GetInfo();
            }
        }
        public void BorrowBook(out string _name)
        {
            _name = Console.ReadLine();
            foreach (Book book in _books)
            {
                if (book._name == _name)
                {
                    if (book._isaviable)
                    {
                        book._isaviable = false;
                        Console.WriteLine($"Kitap goturuldu{book._name}");
                    }
                    else
                    {
                        Console.WriteLine($"{book._name} goturulub ");
                    }
                    return;
                }
            }
            Console.WriteLine($"{_name} Bele bir kitab movcud deyil");
        }
        public void ReturnBook(out string _name)
        {
            _name = Console.ReadLine();
            foreach (Book book in _books)
            {
                if (book._name == _name) { }
                {
                    if (!book._isaviable)
                    {
                        book._isaviable = true;
                        Console.WriteLine($"Kitap qaytarildi{book._name}");
                    }
                    else
                    {
                        Console.WriteLine($"{book._name} Qaytarilub");
                    }
                    return;
                }
            }
        }
        public void SearchByAuthor(out string _author)
        {
            _author = Console.ReadLine();
            foreach (Book book in _books)
            {
                if (book._author == _author)
                {
                    book.GetInfo();
                }
            }
        }

    }
}
