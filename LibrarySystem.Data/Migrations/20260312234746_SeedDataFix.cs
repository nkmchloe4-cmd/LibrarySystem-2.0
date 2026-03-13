using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibrarySystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "MemberSince",
                table: "Members",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "ISBN", "IsAvailable", "PublishedYear", "Title" },
                values: new object[,]
                {
                    { 1, "F. Scott Fitzgerald", "9780743273565", true, 1925, "The Great Gatsby" },
                    { 2, "George Orwell", "9780451524935", true, 1949, "1984" },
                    { 3, "Harper Lee", "9780061120084", true, 1960, "To Kill a Mockingbird" },
                    { 4, "Jane Austen", "9780141439518", true, 1813, "Pride and Prejudice" },
                    { 5, "J.R.R. Tolkien", "9780547928227", true, 1937, "The Hobbit" }
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "Email", "MemberId", "MemberSince", "Name" },
                values: new object[,]
                {
                    { 1, "alice@example.com", "M001", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alice Johnson" },
                    { 2, "bob@example.com", "M002", new DateTime(2024, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bob Smith" },
                    { 3, "charlie@example.com", "M003", new DateTime(2024, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Charlie Brown" },
                    { 4, "diana@example.com", "M004", new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Diana Prince" },
                    { 5, "ethan@example.com", "M005", new DateTime(2024, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ethan Clark" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "MemberSince",
                table: "Members");
        }
    }
}
