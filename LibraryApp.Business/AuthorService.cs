using System;
using System.Collections.Generic;
using System.Linq;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class AuthorService
    {
        private readonly IBaseRepository<Author> _authorRepository = new AuthorRepository();
        private readonly IBaseRepository<Book> _bookRepository = new BookRepository();

        public List<Author> GetAll()
        {
            return _authorRepository.GetAll();
        }

        public Author GetById(int id)
        {
            return _authorRepository.GetById(id);
        }

        public void Add(Author author)
        {
            Validate(author);
            _authorRepository.Add(author);
        }

        public void Update(Author author)
        {
            Validate(author);
            _authorRepository.Update(author);
        }

        public void Delete(int id)
        {
            if (_bookRepository.GetAll().Any(b => b.AuthorId == id))
                throw new Exception("Bu müəllifin kitabları var, əvvəlcə onları silin.");

            _authorRepository.Delete(id);
        }

        private void Validate(Author author)
        {
            if (string.IsNullOrWhiteSpace(author.FirstName) || string.IsNullOrWhiteSpace(author.LastName))
                throw new Exception("Müəllifin adı və soyadı boş ola bilməz.");
        }
    }
}
