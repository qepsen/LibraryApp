# Library Application with Entity Framework Core

This is a console application that demonstrates the use of Entity Framework Core with PostgreSQL.

## About the Project

The application is a library system that manages books, authors, categories, and borrowers. It demonstrates important concepts in Entity Framework Core:

## Application Features

The application has a menu with the following features:

### Display Data
1. **Show all books** - Lists all books with author and category
2. **Show all authors** - Lists all registered authors
3. **Show all borrowers** - Lists all borrowers
4. **Show all categories** - Lists all categories
11. **Show active loans** - Shows books currently on loan
14. **Show authors with books** - Demonstrates Include for 1-M relation

### Create Data
5. **Add new book** - Create a new book and link to author and category
6. **Add new author** - Register new author
7. **Add new borrower** - Register new borrower
8. **Add new category** - Register new category
9. **Borrow a book** - Creates an M-M relation between book and borrower

### Update Data
10. **Return a book** - Updates a loan with return date
12. **Update book** - Change book information

### Delete Data
13. **Delete book** - Removes a book from the database

### Advanced Features
15. **Show statistics** - Demonstrates aggregation
16. **Show book lists** - Demonstrates projection with Select()
17. **Move book to another category** - Demonstrates explicit transaction

## Technical Details

### Entities

#### Book
- **Id**: Primary key
- **Title**: Required, max 200 characters
- **ISBN**: Required, max 13 characters, unique
- **PublicationYear**: Year book was published, must be > 1000 (Check Constraint)
- **AuthorId**: Foreign key to Author
- **CategoryId**: Foreign key to Category (optional)

#### Author
- **Id**: Primary key
- **Name**: Required, max 100 characters
- **Country**: Optional, max 100 characters
- **BirthYear**: Optional

#### Category
- **Id**: Primary key
- **Name**: Required, max 50 characters, unique
- **Description**: Optional, max 200 characters

#### Borrower
- **Id**: Primary key
- **Name**: Required, max 100 characters
- **Email**: Required, must be valid email, unique
- **Phone**: Optional, max 20 characters
- **RegistrationDate**: Date borrower was registered, default CURRENT_TIMESTAMP

#### BookBorrower (Join table)
- **BookId**: Part of composite primary key
- **BorrowerId**: Part of composite primary key
- **BorrowDate**: When book was borrowed
- **ReturnDate**: When book was returned (null if not returned)

### Relations

1. **1-M relation (Author → Book)**
   - One author can have written many books
   - Configured with Fluent API: `HasOne`/`WithMany`
   - OnDelete: Restrict (cannot delete author with books)

2. **1-M relation (Category → Book)**
   - One category can have many books
   - Configured with Fluent API: `HasOne`/`WithMany`
   - OnDelete: SetNull (book's category becomes null if category is deleted)

3. **M-M relation (Book ↔ Borrower)**
   - One book can be borrowed by many borrowers
   - One borrower can borrow many books
   - Uses join table `BookBorrower`
   - Composite primary key: (BookId, BorrowerId)
   - Configured with Fluent API

### Constraints (Fluent API)

The project uses **Fluent API** to configure constraints:

1. **Foreign Keys with OnDelete behavior**: 
   - Author → Book (Restrict)
   - Category → Book (SetNull)
   - BookBorrower relations (Cascade)

2. **Unique Indexes**:
   - ISBN (Book) - `HasIndex().IsUnique()`
   - Email (Borrower) - `HasIndex().IsUnique()`
   - Name (Category) - `HasIndex().IsUnique()`

3. **Required with Fluent API**:
   - Title (Book) - `IsRequired()`
   - AuthorId - `IsRequired()`

4. **MaxLength with Fluent API**:
   - Title - `HasMaxLength(200)`

5. **Check Constraint**:
   - PublicationYear > 1000 - `HasCheckConstraint()`

6. **Default Value**:
   - RegistrationDate - `HasDefaultValueSql("CURRENT_TIMESTAMP")`

7. **Composite primary key**:
   - BookBorrower (BookId, BorrowerId) - `HasKey()`

### Seed Data

The database contains test data:
- 3 authors
- 3 categories
- 5 books
- 3 borrowers
- 3 loans

## Examples of EF Core Features

### Include (Eager Loading)
```csharp
var books = context.Books
    .AsNoTracking()
    .Include(b => b.Author)
    .Include(b => b.Category)
    .ToList();
```

### AsNoTracking
```csharp
var authors = context.Authors
    .AsNoTracking()
    .ToList();
```

### Select - Projection
```csharp
var simpleBookList = context.Books
    .AsNoTracking()
    .Select(b => new {
        Title = b.Title,
        Author = b.Author.Name
    })
    .ToList();
```

### Aggregation
```csharp
var bookCount = context.Books.AsNoTracking().Count();

var averageYear = context.Books
    .AsNoTracking()
    .Average(b => b.PublicationYear);

var booksPerCategory = context.Books
    .AsNoTracking()
    .GroupBy(b => b.Category.Name)
    .Select(g => new { Category = g.Key, Count = g.Count() })
    .ToList();
```

### Explicit Transaction
```csharp
using var transaction = context.Database.BeginTransaction();
try
{
    book.CategoryId = newCategoryId;
    context.SaveChanges();
    
    transaction.Commit();
}
catch (Exception)
{
    transaction.Rollback();
}
```

### Where (Filtering)
```csharp
var activeLoans = context.BookBorrowers
    .AsNoTracking()
    .Where(bb => bb.ReturnDate == null)
    .ToList();
```

### Add (Create)
```csharp
var newBook = new Book { Title = "...", ISBN = "..." };
context.Books.Add(newBook);
context.SaveChanges();
```

### Update (Update)
```csharp
var book = context.Books.Find(id);
book.Title = "New title";
context.SaveChanges();
```

### Remove (Delete)
```csharp
var book = context.Books.Find(id);
context.Books.Remove(book);
context.SaveChanges();
```

## Troubleshooting

### Problem: "dotnet ef not found"
**Solution**: Install EF Core tool
```bash
dotnet tool install --global dotnet-ef
```

### Problem: "Could not connect to the database"
**Solution**: 
1. Check that PostgreSQL service is running
2. Verify connection string in `LibraryContext.cs`
3. Check username and password

### Problem: Migration already exists
**Solution**: Remove Migrations folder and create migration again
```bash
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

