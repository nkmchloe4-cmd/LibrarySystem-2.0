using LibrarySystem.Core.Models;
using LibrarySystem.Data;
using LibrarySystem.Data.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LibrarySystem.Tests;

public class BookServiceTests
{
    [Fact]
    public async Task AddBookAsync_ShouldSaveBookToDatabase()
    {
        using var context = TestHelper.CreateContext();
        var service = new BookService(context);
        var book = new Book("Clean Code", "Robert Martin", "9780132350884", 2008);

        await service.AddBookAsync(book);

        var saved = await context.Books.FirstOrDefaultAsync(b => b.ISBN == "9780132350884");
        Assert.NotNull(saved);
        Assert.Equal("Clean Code", saved.Title);
    }

    [Fact]
    public async Task GetAllBooksAsync_ShouldReturnAllBooks()
    {
        using var context = TestHelper.CreateContext();
        var service = new BookService(context);
        context.Books.AddRange(
            new Book("Book A", "Author A", "ISBN001", 2020),
            new Book("Book B", "Author B", "ISBN002", 2021),
            new Book("Book C", "Author C", "ISBN003", 2022)
        );
        await context.SaveChangesAsync();

        var books = await service.GetAllBooksAsync();

        // Seed data adds 5 books, plus our 3
        Assert.Equal(8, books.Count);
    }

    [Fact]
    public async Task GetBookByIdAsync_ShouldReturnCorrectBook()
    {
        using var context = TestHelper.CreateContext();
        var service = new BookService(context);
        var book = new Book("Test Book", "Test Author", "ISBN-TEST", 2023);
        context.Books.Add(book);
        await context.SaveChangesAsync();

        var result = await service.GetBookByIdAsync(book.Id);

        Assert.NotNull(result);
        Assert.Equal("Test Book", result.Title);
    }

    [Fact]
    public async Task GetBookByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        using var context = TestHelper.CreateContext();
        var service = new BookService(context);

        var result = await service.GetBookByIdAsync(9999);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateBookAsync_ShouldUpdateBook()
    {
        using var context = TestHelper.CreateContext();
        var service = new BookService(context);
        var book = new Book("Old Title", "Author", "ISBN-UPD", 2020);
        context.Books.Add(book);
        await context.SaveChangesAsync();

        book.Title = "New Title";
        await service.UpdateBookAsync(book);

        var updated = await context.Books.FindAsync(book.Id);
        Assert.Equal("New Title", updated!.Title);
    }

    [Fact]
    public async Task DeleteBookAsync_ShouldRemoveBook()
    {
        using var context = TestHelper.CreateContext();
        var service = new BookService(context);
        var book = new Book("To Delete", "Author", "ISBN-DEL", 2020);
        context.Books.Add(book);
        await context.SaveChangesAsync();
        int id = book.Id;

        await service.DeleteBookAsync(id);

        var deleted = await context.Books.FindAsync(id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task SearchBooksAsync_ShouldFindByTitle()
    {
        using var context = TestHelper.CreateContext();
        var service = new BookService(context);
        context.Books.AddRange(
            new Book("The Hobbit", "Tolkien", "ISBN-H1", 1937),
            new Book("Lord of the Rings", "Tolkien", "ISBN-H2", 1954),
            new Book("1984", "Orwell", "ISBN-H3", 1949)
        );
        await context.SaveChangesAsync();

        var results = await service.SearchBooksAsync("Tolkien");

        Assert.All(results, b => Assert.Contains("Tolkien", b.Author));
    }
}