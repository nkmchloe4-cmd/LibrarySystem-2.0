using LibrarySystem.Core.Models;
using LibrarySystem.Data.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LibrarySystem.Tests;

public class MemberServiceTests
{
    [Fact]
    public async Task AddMemberAsync_ShouldSaveMemberToDatabase()
    {
        using var context = TestHelper.CreateContext();
        var service = new MemberService(context);
        var member = new Member("Jane Doe", "M100", "jane@test.com");

        await service.AddMemberAsync(member);

        var saved = await context.Members.FirstOrDefaultAsync(m => m.Email == "jane@test.com");
        Assert.NotNull(saved);
        Assert.Equal("Jane Doe", saved.Name);
    }

    [Fact]
    public async Task DeleteMemberAsync_ShouldRemoveMember()
    {
        using var context = TestHelper.CreateContext();
        var service = new MemberService(context);
        var member = new Member("To Delete", "M101", "delete@test.com");
        context.Members.Add(member);
        await context.SaveChangesAsync();
        int id = member.Id;

        await service.DeleteMemberAsync(id);

        var deleted = await context.Members.FindAsync(id);
        Assert.Null(deleted);
    }

    [Fact]
    public void Member_Matches_ShouldFindByName()
    {
        var member = new Member("Alice Johnson", "M200", "alice@test.com");

        Assert.True(member.Matches("alice"));
        Assert.True(member.Matches("johnson"));
        Assert.False(member.Matches("xyz"));
    }

    [Fact]
    public async Task BorrowAndReturn_ShouldRestoreBookAvailability()
    {
        using var context = TestHelper.CreateContext();
        var loanService = new LoanService(context);
        var bookService = new BookService(context);

        var book = new Book("Full Cycle Book", "Author", "ISBN-FC1", 2020) { IsAvailable = true };
        var member = new Member("Cycle User", "M994", "cycle@test.com");
        context.Books.Add(book);
        context.Members.Add(member);
        await context.SaveChangesAsync();

        // Borrow
        var loan = await loanService.BorrowBookAsync(book.Id, member.Id, DateTime.Now.AddDays(14));
        Assert.NotNull(loan);
        var borrowedBook = await bookService.GetBookByIdAsync(book.Id);
        Assert.False(borrowedBook!.IsAvailable);

        // Return
        var result = await loanService.ReturnBookAsync(loan.Id);
        Assert.True(result);
        var returnedBook = await bookService.GetBookByIdAsync(book.Id);
        Assert.True(returnedBook!.IsAvailable);
    }
}