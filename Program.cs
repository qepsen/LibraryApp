using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Library Application ---\n");

            using var context = new LibraryContext();
            context.Database.EnsureCreated();
            Console.WriteLine("Database is ready!\n");

            bool running = true;
            while (running)
            {
                Console.WriteLine("\nMAIN MENU");
                Console.WriteLine("1. Show all books | 2. Show all authors | 3. Show all borrowers");
                Console.WriteLine("4. Add book | 5. Add author | 6. Add borrower");
                Console.WriteLine("7. Borrow book | 8. Return book | 9. Show active loans");
                Console.WriteLine("10. Update book | 11. Delete book | 12. Show authors with books");
                Console.WriteLine("13. Show statistics | 14. Show book lists | 15. Move book to category");
                Console.WriteLine("0. Exit");
                Console.Write("\nSelect: ");

                switch (Console.ReadLine())
                {
                    case "1": ShowAllBooks(context); break;
                    case "2": ShowAllAuthors(context); break;
                    case "3": ShowAllBorrowers(context); break;
                    case "4": AddBook(context); break;
                    case "5": AddAuthor(context); break;
                    case "6": AddBorrower(context); break;
                    case "7": BorrowBook(context); break;
                    case "8": ReturnBook(context); break;
                    case "9": ShowActiveLoans(context); break;
                    case "10": UpdateBook(context); break;
                    case "11": DeleteBook(context); break;
                    case "12": ShowAuthorsWithBooks(context); break;
                    case "13": ShowStatistics(context); break;
                    case "14": ShowBookLists(context); break;
                    case "15": MoveBookToCategory(context); break;
                    case "0": running = false; Console.WriteLine("\nThank you!"); break;
                    default: Console.WriteLine("\nInvalid choice."); break;
                }
            }
        }

        static void ShowAllBooks(LibraryContext context)
        {
            Console.WriteLine("\n--- All books ---");
            context.Books.AsNoTracking().Include(b => b.Author).Include(b => b.Category).ToList()
                .ForEach(b => Console.WriteLine($"[{b.Id}] {b.Title} by {b.Author.Name} ({b.Category?.Name ?? "No category"}) - {b.ISBN}"));
        }

        static void ShowAllAuthors(LibraryContext context)
        {
            Console.WriteLine("\n--- All authors ---");
            context.Authors.AsNoTracking().ToList()
                .ForEach(a => Console.WriteLine($"[{a.Id}] {a.Name} ({a.Country ?? "Unknown"}, {a.BirthYear?.ToString() ?? "Unknown"})"));
        }

        static void ShowAllBorrowers(LibraryContext context)
        {
            Console.WriteLine("\n--- All borrowers ---");
            context.Borrowers.AsNoTracking().ToList()
                .ForEach(b => Console.WriteLine($"[{b.Id}] {b.Name} - {b.Email} ({b.Phone ?? "N/A"})"));
        }

        static void AddBook(LibraryContext context)
        {
            Console.Write("\nTitle: ");
            var title = Console.ReadLine();
            Console.Write("ISBN: ");
            var isbn = Console.ReadLine();
            Console.Write("Publication year: ");
            var year = int.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine("\nAuthors:");
            context.Authors.AsNoTracking().ToList().ForEach(a => Console.WriteLine($"{a.Id}. {a.Name}"));
            Console.Write("Select author ID: ");
            var authorId = int.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine("\nCategories:");
            context.Categories.AsNoTracking().ToList().ForEach(c => Console.WriteLine($"{c.Id}. {c.Name}"));
            Console.Write("Select category ID (or leave empty): ");
            var categoryInput = Console.ReadLine();
            int? categoryId = string.IsNullOrEmpty(categoryInput) ? null : int.Parse(categoryInput);

            context.Books.Add(new Book { Title = title ?? "", ISBN = isbn ?? "", PublicationYear = year, AuthorId = authorId, CategoryId = categoryId });
            context.SaveChanges();
            Console.WriteLine($"\nBook '{title}' added!");
        }

        static void AddAuthor(LibraryContext context)
        {
            Console.Write("\nName: ");
            var name = Console.ReadLine();
            Console.Write("Country: ");
            var country = Console.ReadLine();
            Console.Write("Birth year (or leave empty): ");
            var yearInput = Console.ReadLine();

            context.Authors.Add(new Author { Name = name ?? "", Country = country, BirthYear = string.IsNullOrEmpty(yearInput) ? null : int.Parse(yearInput) });
            context.SaveChanges();
            Console.WriteLine($"\nAuthor '{name}' added!");
        }

        static void AddBorrower(LibraryContext context)
        {
            Console.Write("\nName: ");
            var name = Console.ReadLine();
            Console.Write("Email: ");
            var email = Console.ReadLine();
            Console.Write("Phone (optional): ");
            var phone = Console.ReadLine();

            context.Borrowers.Add(new Borrower { Name = name ?? "", Email = email ?? "", Phone = string.IsNullOrEmpty(phone) ? null : phone, RegistrationDate = DateTime.Now });
            context.SaveChanges();
            Console.WriteLine($"\nBorrower '{name}' added!");
        }

        static void BorrowBook(LibraryContext context)
        {
            Console.WriteLine("\nBooks:");
            context.Books.AsNoTracking().Include(b => b.Author).ToList().ForEach(b => Console.WriteLine($"{b.Id}. {b.Title} by {b.Author.Name}"));
            Console.Write("Select book ID: ");
            var bookId = int.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine("\nBorrowers:");
            context.Borrowers.AsNoTracking().ToList().ForEach(b => Console.WriteLine($"{b.Id}. {b.Name}"));
            Console.Write("Select borrower ID: ");
            var borrowerId = int.Parse(Console.ReadLine() ?? "0");

            context.BookBorrowers.Add(new BookBorrower { BookId = bookId, BorrowerId = borrowerId, BorrowDate = DateTime.Now });
            context.SaveChanges();
            Console.WriteLine("\nBook borrowed!");
        }

        static void ReturnBook(LibraryContext context)
        {
            var activeLoans = context.BookBorrowers.Include(bb => bb.Book).Include(bb => bb.Borrower)
                .Where(bb => bb.ReturnDate == null).ToList();

            if (!activeLoans.Any())
            {
                Console.WriteLine("\nNo active loans.");
                return;
            }

            Console.WriteLine("\nActive loans:");
            for (int i = 0; i < activeLoans.Count; i++)
                Console.WriteLine($"{i + 1}. '{activeLoans[i].Book.Title}' borrowed by {activeLoans[i].Borrower.Name}");

            Console.Write("Select loan number: ");
            var choice = int.Parse(Console.ReadLine() ?? "0") - 1;

            if (choice >= 0 && choice < activeLoans.Count)
            {
                activeLoans[choice].ReturnDate = DateTime.Now;
                context.SaveChanges();
                Console.WriteLine("\nBook returned!");
            }
        }

        static void ShowActiveLoans(LibraryContext context)
        {
            Console.WriteLine("\n--- Active loans ---");
            context.BookBorrowers.AsNoTracking().Include(bb => bb.Book).ThenInclude(b => b.Author).Include(bb => bb.Borrower)
                .Where(bb => bb.ReturnDate == null).ToList()
                .ForEach(loan => Console.WriteLine($"{loan.Book.Title} by {loan.Book.Author.Name} - Borrowed by {loan.Borrower.Name} ({(DateTime.Now - loan.BorrowDate).Days} days ago)"));
        }

        static void UpdateBook(LibraryContext context)
        {
            Console.WriteLine("\nBooks:");
            context.Books.AsNoTracking().ToList().ForEach(b => Console.WriteLine($"{b.Id}. {b.Title}"));
            Console.Write("Select book ID: ");
            var bookId = int.Parse(Console.ReadLine() ?? "0");

            var book = context.Books.Find(bookId);
            if (book == null) { Console.WriteLine("Book not found."); return; }

            Console.Write($"New title (current: {book.Title}): ");
            var newTitle = Console.ReadLine();
            if (!string.IsNullOrEmpty(newTitle))
            {
                book.Title = newTitle;
                context.SaveChanges();
                Console.WriteLine("\nBook updated!");
            }
        }

        static void DeleteBook(LibraryContext context)
        {
            Console.WriteLine("\nBooks:");
            context.Books.AsNoTracking().Include(b => b.Author).ToList().ForEach(b => Console.WriteLine($"{b.Id}. {b.Title} by {b.Author.Name}"));
            Console.Write("Select book ID to delete: ");
            var bookId = int.Parse(Console.ReadLine() ?? "0");

            var book = context.Books.Find(bookId);
            if (book == null) { Console.WriteLine("Book not found."); return; }

            Console.Write($"Delete '{book.Title}'? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                context.Books.Remove(book);
                context.SaveChanges();
                Console.WriteLine("\nBook deleted!");
            }
        }

        static void ShowAuthorsWithBooks(LibraryContext context)
        {
            Console.WriteLine("\n--- Authors with books ---");
            context.Authors.AsNoTracking().Include(a => a.Books).ToList().ForEach(a =>
            {
                Console.WriteLine($"\n{a.Name} ({a.Country}) - {a.Books.Count} books");
                a.Books.ToList().ForEach(b => Console.WriteLine($"  - {b.Title} ({b.PublicationYear})"));
            });
        }

        static void ShowStatistics(LibraryContext context)
        {
            Console.WriteLine("\n--- Statistics ---");

            Console.WriteLine("\nBooks per category:");
            context.Books.AsNoTracking().GroupBy(b => b.Category!.Name)
                .Select(g => new { Category = g.Key, Count = g.Count() }).ToList()
                .ForEach(x => Console.WriteLine($"  {x.Category}: {x.Count}"));

            Console.WriteLine($"\nTotal books: {context.Books.AsNoTracking().Count()}");
            Console.WriteLine($"Average publication year: {context.Books.AsNoTracking().Average(b => b.PublicationYear):F0}");
            Console.WriteLine($"Active loans: {context.BookBorrowers.AsNoTracking().Count(bb => bb.ReturnDate == null)}");

            Console.WriteLine("\nMost borrowed books:");
            context.BookBorrowers.AsNoTracking().GroupBy(bb => bb.Book!.Title)
                .Select(g => new { Title = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count).Take(3).ToList()
                .ForEach(x => Console.WriteLine($"  {x.Title}: {x.Count} loans"));
        }

        static void ShowBookLists(LibraryContext context)
        {
            Console.WriteLine("\n--- Book lists ---");
            context.Books.AsNoTracking().Select(b => new { b.Title, Author = b.Author.Name, Category = b.Category != null ? b.Category.Name : "No category" })
                .ToList().ForEach(x => Console.WriteLine($"  {x.Title} by {x.Author} - {x.Category}"));
        }

        static void MoveBookToCategory(LibraryContext context)
        {
            Console.WriteLine("\nBooks:");
            context.Books.AsNoTracking().Include(b => b.Category).ToList()
                .ForEach(b => Console.WriteLine($"{b.Id}. {b.Title} (Category: {b.Category?.Name ?? "None"})"));
            Console.Write("Select book ID: ");
            var bookId = int.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine("\nCategories:");
            context.Categories.AsNoTracking().ToList().ForEach(c => Console.WriteLine($"{c.Id}. {c.Name}"));
            Console.Write("Select new category ID: ");
            var newCategoryId = int.Parse(Console.ReadLine() ?? "0");

            using var transaction = context.Database.BeginTransaction();
            try
            {
                var book = context.Books.Find(bookId);
                if (book == null) { Console.WriteLine("Book not found."); return; }

                book.CategoryId = newCategoryId;
                context.SaveChanges();
                transaction.Commit();
                Console.WriteLine($"\nBook '{book.Title}' moved to new category!");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine($"\nError: {ex.Message}");
            }
        }
    }
}