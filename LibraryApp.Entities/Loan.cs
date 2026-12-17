using System;

namespace LibraryApp.Entities
{
    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime LoanDate { get; set; }

        // null - kitab hələ qaytarılmayıb
        public DateTime? ReturnDate { get; set; }

        // Loans cədvəlində yoxdur, JOIN ilə Books və Members-dən oxunur
        public string BookTitle { get; set; }
        public string MemberName { get; set; }
    }
}
