using LibrarySystem.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.Id);

                entity.Property(b => b.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(b => b.Author)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(b => b.ISBN)
                    .IsRequired()
                    .HasMaxLength(13);

                entity.HasIndex(b => b.ISBN)
                    .IsUnique();

                entity.Property(b => b.IsAvailable)
                    .HasDefaultValue(true);
            });



            modelBuilder.Entity<Member>(entity =>
            {
                entity.HasKey(m => m.Id);

                entity.Property(m => m.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(m => m.Email)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.HasIndex(m => m.Email)
                    .IsUnique();

                entity.Property(m => m.MemberId)
                    .IsRequired()
                    .HasMaxLength(50);
            });



            modelBuilder.Entity<Loan>(entity =>
            {
                entity.HasKey(l => l.Id);

                entity.HasOne(l => l.Book)
                    .WithMany(b => b.Loans)
                    .HasForeignKey(l => l.BookId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(l => l.Member)
                    .WithMany(m => m.Loans)
                    .HasForeignKey(l => l.MemberId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Computed properties
                entity.Ignore(l => l.IsReturned);
                entity.Ignore(l => l.IsOverdue);
            });


            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Member>().HasData(
                new Member { Id = 1, Name = "Alice Johnson", MemberId = "M001", Email = "alice@example.com", MemberSince = new DateTime(2024, 1, 10) },
                new Member { Id = 2, Name = "Bob Smith", MemberId = "M002", Email = "bob@example.com", MemberSince = new DateTime(2024, 2, 5) },
                new Member { Id = 3, Name = "Charlie Brown", MemberId = "M003", Email = "charlie@example.com", MemberSince = new DateTime(2024, 3, 12) },
                new Member { Id = 4, Name = "Diana Prince", MemberId = "M004", Email = "diana@example.com", MemberSince = new DateTime(2024, 4, 20) },
                new Member { Id = 5, Name = "Ethan Clark", MemberId = "M005", Email = "ethan@example.com", MemberSince = new DateTime(2024, 5, 18) }
            );

            modelBuilder.Entity<Book>().HasData(
                 new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "9780743273565", PublishedYear = 1925 },
                 new Book { Id = 2, Title = "1984", Author = "George Orwell", ISBN = "9780451524935", PublishedYear = 1949 },
                 new Book { Id = 3, Title = "To Kill a Mockingbird", Author = "Harper Lee", ISBN = "9780061120084", PublishedYear = 1960 },
                 new Book { Id = 4, Title = "Pride and Prejudice", Author = "Jane Austen", ISBN = "9780141439518", PublishedYear = 1813 },
                 new Book { Id = 5, Title = "The Hobbit", Author = "J.R.R. Tolkien", ISBN = "9780547928227", PublishedYear = 1937 }
            );
        }
    }
}
