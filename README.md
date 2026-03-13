
# 📚 LibrarySystem 2.0

A full-stack library management system built with ASP.NET Core Blazor Server and Entity Framework Core.

---

## 🚀 How to Run

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code

### Start the application
```bash
cd LibrarySystem.Web
dotnet run
```
> The SQLite database is created and seeded automatically on first run. No manual migration needed.

### Run tests
```bash
cd LibrarySystem
dotnet test
```
Expected: **16 tests, 0 failed**

---

## 🗂️ Solution Structure
```
LibrarySystem/
├── LibrarySystem.Core/       # Domain models and interfaces
├── LibrarySystem.Data/       # EF Core DbContext, migrations and services
├── LibrarySystem.Tests/      # xUnit unit tests
└── LibrarySystem.Web/        # Blazor Server web application
```

---

## 🗃️ Database Schema

### Books
| Column | Type | Constraints |
|--------|------|-------------|
| Id | INTEGER | Primary Key |
| ISBN | TEXT | Unique, Required |
| Title | TEXT | Required, Max 200 |
| Author | TEXT | Required, Max 100 |
| PublishedYear | INTEGER | Required |
| IsAvailable | INTEGER | Default: true |

### Members
| Column | Type | Constraints |
|--------|------|-------------|
| Id | INTEGER | Primary Key |
| Name | TEXT | Required, Max 100 |
| MemberId | TEXT | Required (e.g. M001) |
| Email | TEXT | Unique, Required |
| MemberSince | TEXT | Required (DateTime) |

### Loans
| Column | Type | Constraints |
|--------|------|-------------|
| Id | INTEGER | Primary Key |
| BookId | INTEGER | FK → Books(Id) |
| MemberId | INTEGER | FK → Members(Id) |
| LoanDate | TEXT | Required (DateTime) |
| DueDate | TEXT | Required (DateTime) |
| ReturnDate | TEXT | Nullable — null = active loan |

**Relationships:** `Books 1──* Loans *──1 Members`

---

## 📄 Pages

| Route | Page | Features |
|-------|------|----------|
| `/` | Home | Statistics dashboard, quick navigation |
| `/books` | Book List | Search, sortable columns, availability indicator |
| `/books/{id}` | Book Details | Loan history, borrow/return buttons |
| `/members` | Members | Active loan count per member, member details |
| `/loans` | Loans | Create loan form, active loans, overdue highlighting |

---

## ✅ Tests (16)

| Category | Count |
|----------|-------|
| Repository/DbContext | 4 |
| CRUD operations | 5 |
| Integration (EF + business logic) | 7 |
| **Total** | **16** |

Run with `dotnet test` — all 16 pass.


---

## 🛠️ Technologies

- ASP.NET Core 8 — Blazor Server
- Entity Framework Core 8
- SQLite
- xUnit + EF Core InMemory
- Bootstrap 5

