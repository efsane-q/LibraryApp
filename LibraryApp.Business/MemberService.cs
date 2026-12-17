using System;
using System.Collections.Generic;
using System.Linq;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class MemberService
    {
        private readonly IBaseRepository<Member> _memberRepository = new MemberRepository();
        private readonly IBaseRepository<Loan> _loanRepository = new LoanRepository();

        public List<Member> GetAll()
        {
            return _memberRepository.GetAll();
        }

        public Member GetById(int id)
        {
            return _memberRepository.GetById(id);
        }

        public void Add(Member member)
        {
            Validate(member);
            _memberRepository.Add(member);
        }

        public void Update(Member member)
        {
            Validate(member);
            _memberRepository.Update(member);
        }

        public void Delete(int id)
        {
            if (_loanRepository.GetAll().Any(l => l.MemberId == id))
                throw new Exception("Bu üzvün icarə qeydləri var, əvvəlcə onları silin.");

            _memberRepository.Delete(id);
        }

        private void Validate(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.FirstName) || string.IsNullOrWhiteSpace(member.LastName))
                throw new Exception("Üzvün adı və soyadı boş ola bilməz.");

            if (string.IsNullOrWhiteSpace(member.Email) || !member.Email.Contains("@"))
                throw new Exception("Email düzgün yazılmayıb.");

            // Bazada da UNIQUE var, burada istifadəçiyə aydın mesaj vermək üçün yoxlanılır
            bool emailExists = _memberRepository.GetAll().Any(m =>
                m.Id != member.Id &&
                string.Equals(m.Email, member.Email, StringComparison.OrdinalIgnoreCase));

            if (emailExists)
                throw new Exception("Bu email ilə üzv artıq var.");
        }
    }
}
