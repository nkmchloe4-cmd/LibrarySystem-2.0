using LibrarySystem.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Data.Services
{
    public class LoanService
    {
        private readonly LibraryContext _context;

        public LoanService(LibraryContext context)
        {
            _context = context;
        }

        public async Task<List<Loan>> GetAllLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Loan?> GetLoanByIdAsync(int id)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<Loan?> BorrowBookAsync(int bookId, int memberId, DateTime dueDate)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null || !book.IsAvailable)
                return null;

            var member = await _context.Members.FindAsync(memberId);
            if (member == null)
                return null;

            var loan = new Loan(bookId, memberId, DateTime.Now, dueDate)
            {
                Book = book,
                Member = member
            };

            book.IsAvailable = false;
            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();
            return loan;
        }

        public async Task<bool> ReturnBookAsync(int loanId)
        {
            var loan = await _context.Loans.FindAsync(loanId);
            if (loan == null || loan.IsReturned)
                return false;

            loan.ReturnDate = DateTime.Now;

            var book = await _context.Books.FindAsync(loan.BookId);
            if (book != null)
                book.IsAvailable = true;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Loan>> GetActiveLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .Where(l => l.ReturnDate == null)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Loan>> GetOverdueLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .Where(l => l.ReturnDate == null && l.DueDate < DateTime.Now)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> CountActiveAsync() =>
        await _context.Loans.CountAsync(l => l.ReturnDate == null);
    }
}