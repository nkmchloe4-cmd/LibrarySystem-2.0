using LibrarySystem.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Data.Services
{
    public class BookService
    {
        private readonly LibraryContext _context;

        public BookService(LibraryContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _context.Books.AsNoTracking().ToListAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Loans)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddBookAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBookAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Book>> SearchBooksAsync(string searchTerm)
        {
            var term = searchTerm.ToLower();
            return await _context.Books
                .Where(b => b.Title.ToLower().Contains(term) ||
                            b.Author.ToLower().Contains(term) ||
                            b.ISBN.ToLower().Contains(term))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> CountAsync() => await _context.Books.CountAsync();
        public async Task<int> CountAvailableAsync() => await _context.Books.CountAsync(b => b.IsAvailable);

    }
}
