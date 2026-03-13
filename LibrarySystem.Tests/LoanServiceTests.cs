using LibrarySystem.Core.Models;
using LibrarySystem.Data.Services;
using Xunit;

namespace LibrarySystem.Tests;

public class LoanServiceTests
{
    [Fact]
    public async Task BorrowBookAsync_ShouldCreateLoanAndMarkBookUnavailable()
    {
        using var context = TestHelper.CreateContext();
        var service = new LoanService(context);
        var book = new Book("Borrow Me", "Author", "ISBN-B1", 2020) { IsAvailable = true };
        var member = new Member("Test User", "M999", "test@test.com");
        context.Books.Add(book);
        context.Members.Add(member);
        await context.SaveChangesAsync();

        var loan = await service.BorrowBookAsync(book.Id, member.Id, DateTime.Now.AddDays(14));

        Assert.NotNull(loan);
        var updatedBook = await context.Books.FindAsync(book.Id);
        Assert.False(updatedBook!.IsAvailable);
    }

    [Fact]
    public async Task BorrowBookAsync_ShouldReturnNull_WhenBookUnavailable()
    {
        using var context = TestHelper.CreateContext();
        var service = new LoanService(context);
        var book = new Book("Taken", "Author", "ISBN-B2", 2020) { IsAvailable = false };
        var member = new Member("Test User", "M998", "test2@test.com");
        context.Books.Add(book);
        context.Members.Add(member);
        await context.SaveChangesAsync();

        var loan = await service.BorrowBookAsync(book.Id, member.Id, DateTime.Now.AddDays(14));

        Assert.Null(loan);
    }

    [Fact]
    public async Task ReturnBookAsync_ShouldMarkLoanReturnedAndBookAvailable()
    {
        using var context = TestHelper.CreateContext();
        var service = new LoanService(context);
        var book = new Book("Return Me", "Author", "ISBN-B3", 2020) { IsAvailable = false };
        var member = new Member("Test User", "M997", "test3@test.com");
        context.Books.Add(book);
        context.Members.Add(member);
        await context.SaveChangesAsync();

        var loan = new Loan(book.Id, member.Id, DateTime.Now.AddDays(-7), DateTime.Now.AddDays(7));
        context.Loans.Add(loan);
        await context.SaveChangesAsync();

        var result = await service.ReturnBookAsync(loan.Id);

        Assert.True(result);
        var updatedBook = await context.Books.FindAsync(book.Id);
        Assert.True(updatedBook!.IsAvailable);
        var updatedLoan = await context.Loans.FindAsync(loan.Id);
        Assert.NotNull(updatedLoan!.ReturnDate);
    }

    [Fact]
    public async Task GetActiveLoansAsync_ShouldReturnOnlyActiveLoans()
    {
        using var context = TestHelper.CreateContext();
        var service = new LoanService(context);
        var book1 = new Book("Active Book", "Author", "ISBN-A1", 2020);
        var book2 = new Book("Returned Book", "Author", "ISBN-A2", 2021);
        var member = new Member("User", "M996", "user@test.com");
        context.Books.AddRange(book1, book2);
        context.Members.Add(member);
        await context.SaveChangesAsync();

        context.Loans.AddRange(
            new Loan(book1.Id, member.Id, DateTime.Now.AddDays(-5), DateTime.Now.AddDays(9)),
            new Loan(book2.Id, member.Id, DateTime.Now.AddDays(-10), DateTime.Now.AddDays(-3))
            { ReturnDate = DateTime.Now.AddDays(-2) }
        );
        await context.SaveChangesAsync();

        var active = await service.GetActiveLoansAsync();

        Assert.All(active, l => Assert.Null(l.ReturnDate));
    }

    [Fact]
    public async Task GetOverdueLoansAsync_ShouldReturnOnlyOverdueLoans()
    {
        using var context = TestHelper.CreateContext();
        var service = new LoanService(context);
        var book1 = new Book("Overdue Book", "Author", "ISBN-O1", 2020);
        var book2 = new Book("Fine Book", "Author", "ISBN-O2", 2021);
        var member = new Member("User", "M995", "over@test.com");
        context.Books.AddRange(book1, book2);
        context.Members.Add(member);
        await context.SaveChangesAsync();

        context.Loans.AddRange(
            // overdue - due date in the past
            new Loan(book1.Id, member.Id, DateTime.Now.AddDays(-20), DateTime.Now.AddDays(-5)),
            // not overdue - due date in the future
            new Loan(book2.Id, member.Id, DateTime.Now, DateTime.Now.AddDays(14))
        );
        await context.SaveChangesAsync();

        var overdue = await service.GetOverdueLoansAsync();

        Assert.Single(overdue);
        Assert.Equal(book1.Id, overdue.First().BookId);
    }
}