using System;
using System.Windows.Forms;
using LibraryApp.Business;
using LibraryApp.Entities;

namespace LibraryApp.UI
{
    public partial class MainForm : Form
    {
        private readonly AuthorService _authorService = new AuthorService();
        private readonly BookService _bookService = new BookService();
        private readonly MemberService _memberService = new MemberService();
        private readonly LoanService _loanService = new LoanService();

        public MainForm()
        {
            InitializeComponent();

            // Sütunlar Designer-də təyin olunub, avtomatik yaradılmasın
            dgvBooks.AutoGenerateColumns = false;
            dgvAuthors.AutoGenerateColumns = false;
            dgvMembers.AutoGenerateColumns = false;
            dgvLoans.AutoGenerateColumns = false;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məlumatlar yüklənmədi. App.config-dəki server adını yoxlayın.\n\n" + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ComboBox-lar cədvəllərdən əvvəl doldurulur ki, seçilmiş sətir onlarda tapılsın
        private void LoadData()
        {
            FillCombo(cmbBookAuthor, _authorService.GetAll(), "FullName");
            FillCombo(cmbLoanBook, _bookService.GetAll(), "Title");
            FillCombo(cmbLoanMember, _memberService.GetAll(), "FullName");

            dgvAuthors.DataSource = _authorService.GetAll();
            dgvBooks.DataSource = _bookService.GetAll();
            dgvMembers.DataSource = _memberService.GetAll();
            dgvLoans.DataSource = _loanService.GetAll();
        }

        // ---------- Kitablar ----------

        private void btnBookAdd_Click(object sender, EventArgs e)
        {
            Execute(() => _bookService.Add(ReadBook(0)));
        }

        private void btnBookUpdate_Click(object sender, EventArgs e)
        {
            Book selected = GetSelected<Book>(dgvBooks);
            if (selected != null)
                Execute(() => _bookService.Update(ReadBook(selected.Id)));
        }

        private void btnBookDelete_Click(object sender, EventArgs e)
        {
            Book selected = GetSelected<Book>(dgvBooks);
            if (selected != null && ConfirmDelete())
                Execute(() => _bookService.Delete(selected.Id));
        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null)
                return;

            Book book = (Book)dgvBooks.CurrentRow.DataBoundItem;
            txtBookTitle.Text = book.Title;
            cmbBookAuthor.SelectedValue = book.AuthorId;
            numBookYear.Value = book.PublishYear;
        }

        private Book ReadBook(int id)
        {
            return new Book
            {
                Id = id,
                Title = txtBookTitle.Text.Trim(),
                AuthorId = GetSelectedId(cmbBookAuthor),
                PublishYear = (int)numBookYear.Value
            };
        }

        // ---------- Müəlliflər ----------

        private void btnAuthorAdd_Click(object sender, EventArgs e)
        {
            Execute(() => _authorService.Add(ReadAuthor(0)));
        }

        private void btnAuthorUpdate_Click(object sender, EventArgs e)
        {
            Author selected = GetSelected<Author>(dgvAuthors);
            if (selected != null)
                Execute(() => _authorService.Update(ReadAuthor(selected.Id)));
        }

        private void btnAuthorDelete_Click(object sender, EventArgs e)
        {
            Author selected = GetSelected<Author>(dgvAuthors);
            if (selected != null && ConfirmDelete())
                Execute(() => _authorService.Delete(selected.Id));
        }

        private void dgvAuthors_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAuthors.CurrentRow == null)
                return;

            Author author = (Author)dgvAuthors.CurrentRow.DataBoundItem;
            txtAuthorFirstName.Text = author.FirstName;
            txtAuthorLastName.Text = author.LastName;
        }

        private Author ReadAuthor(int id)
        {
            return new Author
            {
                Id = id,
                FirstName = txtAuthorFirstName.Text.Trim(),
                LastName = txtAuthorLastName.Text.Trim()
            };
        }

        // ---------- Üzvlər ----------

        private void btnMemberAdd_Click(object sender, EventArgs e)
        {
            Execute(() => _memberService.Add(ReadMember(0)));
        }

        private void btnMemberUpdate_Click(object sender, EventArgs e)
        {
            Member selected = GetSelected<Member>(dgvMembers);
            if (selected != null)
                Execute(() => _memberService.Update(ReadMember(selected.Id)));
        }

        private void btnMemberDelete_Click(object sender, EventArgs e)
        {
            Member selected = GetSelected<Member>(dgvMembers);
            if (selected != null && ConfirmDelete())
                Execute(() => _memberService.Delete(selected.Id));
        }

        private void dgvMembers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMembers.CurrentRow == null)
                return;

            Member member = (Member)dgvMembers.CurrentRow.DataBoundItem;
            txtMemberFirstName.Text = member.FirstName;
            txtMemberLastName.Text = member.LastName;
            txtMemberEmail.Text = member.Email;
            txtMemberPhone.Text = member.Phone;
        }

        private Member ReadMember(int id)
        {
            return new Member
            {
                Id = id,
                FirstName = txtMemberFirstName.Text.Trim(),
                LastName = txtMemberLastName.Text.Trim(),
                Email = txtMemberEmail.Text.Trim(),
                Phone = txtMemberPhone.Text.Trim() == "" ? null : txtMemberPhone.Text.Trim()
            };
        }

        // ---------- İcarələr ----------

        private void btnLoanAdd_Click(object sender, EventArgs e)
        {
            Execute(() => _loanService.Add(ReadLoan(0)));
        }

        private void btnLoanUpdate_Click(object sender, EventArgs e)
        {
            Loan selected = GetSelected<Loan>(dgvLoans);
            if (selected != null)
                Execute(() => _loanService.Update(ReadLoan(selected.Id)));
        }

        private void btnLoanDelete_Click(object sender, EventArgs e)
        {
            Loan selected = GetSelected<Loan>(dgvLoans);
            if (selected != null && ConfirmDelete())
                Execute(() => _loanService.Delete(selected.Id));
        }

        private void dgvLoans_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLoans.CurrentRow == null)
                return;

            Loan loan = (Loan)dgvLoans.CurrentRow.DataBoundItem;
            cmbLoanBook.SelectedValue = loan.BookId;
            cmbLoanMember.SelectedValue = loan.MemberId;
            dtpLoanLoanDate.Value = loan.LoanDate;
            dtpLoanReturnDate.Value = loan.ReturnDate ?? DateTime.Today;
            dtpLoanReturnDate.Checked = loan.ReturnDate.HasValue;
        }

        private Loan ReadLoan(int id)
        {
            return new Loan
            {
                Id = id,
                BookId = GetSelectedId(cmbLoanBook),
                MemberId = GetSelectedId(cmbLoanMember),
                LoanDate = dtpLoanLoanDate.Value.Date,
                ReturnDate = dtpLoanReturnDate.Checked ? dtpLoanReturnDate.Value.Date : (DateTime?)null
            };
        }

        // ---------- Köməkçi metodlar ----------

        // Əməliyyatı icra edir, sonra cədvəlləri yeniləyir. Xəta olsa mesaj göstərir
        private void Execute(Action action)
        {
            try
            {
                action();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static T GetSelected<T>(DataGridView dgv) where T : class
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Əvvəlcə cədvəldən sətir seçin.", "Məlumat");
                return null;
            }

            return (T)dgv.CurrentRow.DataBoundItem;
        }

        private static bool ConfirmDelete()
        {
            return MessageBox.Show("Seçilmiş sətir silinsin?", "Təsdiq",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private static int GetSelectedId(ComboBox combo)
        {
            return combo.SelectedValue == null ? 0 : (int)combo.SelectedValue;
        }

        private static void FillCombo(ComboBox combo, object data, string displayMember)
        {
            combo.DisplayMember = displayMember;
            combo.ValueMember = "Id";
            combo.DataSource = data;
        }
    }
}
