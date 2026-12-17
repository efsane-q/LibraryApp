using System;
using System.Collections.Generic;
using System.Linq;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class LoanService
    {
        private readonly IBaseRepository<Loan> _loanRepository = new LoanRepository();

        public List<Loan> GetAll()
        {
            return _loanRepository.GetAll();
        }

        public Loan GetById(int id)
        {
            return _loanRepository.GetById(id);
        }

        public void Add(Loan loan)
        {
            Validate(loan);
            _loanRepository.Add(loan);
        }

        public void Update(Loan loan)
        {
            Validate(loan);
            _loanRepository.Update(loan);
        }

        public void Delete(int id)
        {
            _loanRepository.Delete(id);
        }

        private void Validate(Loan loan)
        {
            if (loan.BookId <= 0 || loan.MemberId <= 0)
                throw new Exception("Kitab və üzv seçilməlidir.");

            if (loan.ReturnDate.HasValue && loan.ReturnDate.Value.Date < loan.LoanDate.Date)
                throw new Exception("Qaytarma tarixi götürmə tarixindən əvvəl ola bilməz.");

            // Qaytarılmamış kitab ikinci dəfə verilə bilməz
            bool bookIsOut = !loan.ReturnDate.HasValue && _loanRepository.GetAll().Any(l =>
                l.Id != loan.Id &&
                l.BookId == loan.BookId &&
                !l.ReturnDate.HasValue);

            if (bookIsOut)
                throw new Exception("Bu kitab hazırda başqa üzvdədir.");
        }
    }
}
