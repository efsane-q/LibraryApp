using System;
using System.Collections.Generic;
using System.Linq;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class BookService
    {
        private readonly IBaseRepository<Book> _bookRepository = new BookRepository();
        private readonly IBaseRepository<Loan> _loanRepository = new LoanRepository();

        public List<Book> GetAll()
        {
            return _bookRepository.GetAll();
        }

        public Book GetById(int id)
        {
            return _bookRepository.GetById(id);
        }

        public void Add(Book book)
        {
            Validate(book);
            _bookRepository.Add(book);
        }

        public void Update(Book book)
        {
            Validate(book);
            _bookRepository.Update(book);
        }

        public void Delete(int id)
        {
            if (_loanRepository.GetAll().Any(l => l.BookId == id))
                throw new Exception("Bu kitabın icarə qeydləri var, əvvəlcə onları silin.");

            _bookRepository.Delete(id);
        }

        private void Validate(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new Exception("Kitabın adı boş ola bilməz.");

            if (book.AuthorId <= 0)
                throw new Exception("Müəllif seçilməyib.");

            if (book.PublishYear > DateTime.Now.Year)
                throw new Exception("Nəşr ili gələcək il ola bilməz.");
        }
    }
}
