namespace LibrarySystem.Core.Models
{
    public class Loan
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; } = default!;

        public int MemberId { get; set; }
        public Member Member { get; set; } = default!;

        public DateTime LoanDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public bool IsReturned => ReturnDate != null;
        public bool IsOverdue => !IsReturned && DateTime.Now > DueDate;

        public Loan() { }

        public Loan(int bookId, int memberId, DateTime loanDate, DateTime dueDate)
        {
            BookId = bookId;
            MemberId = memberId;
            LoanDate = loanDate;
            DueDate = dueDate;
        }
    }
}
