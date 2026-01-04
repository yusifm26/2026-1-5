using SonTapDek30.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SonTapDek30.Services
{
    internal class BookService
    {
        public Book[] GetAll()
        {
            Book b1 = new Book { Id = 1, Name = "Wretches", PageCount = 450, AuthorName = "Victor" };
            Book b2 = new Book { Id = 2, Name = "Crime and Punishment", PageCount = 300, AuthorName = "Fyodor" };
            Book b3 = new Book { Id = 3, Name = "The Little Prince", PageCount = 500, AuthorName = "Antoine" };

            return new Book[] { b1, b2, b3 };
        }
    }
}