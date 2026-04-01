using Microsoft.EntityFrameworkCore;
using LibraryApp.Models;

namespace LibraryApp.Data
{
    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Borrower> Borrowers { get; set; }
        public DbSet<BookBorrower> BookBorrowers { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=library;Username=postgres;Password=postgres");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BookBorrower>().HasKey(bb => new { bb.BookId, bb.BorrowerId });

            modelBuilder.Entity<BookBorrower>().HasOne(bb => bb.Book).WithMany(b => b.BookBorrowers)
                .HasForeignKey(bb => bb.BookId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BookBorrower>().HasOne(bb => bb.Borrower).WithMany(b => b.BookBorrowers)
                .HasForeignKey(bb => bb.BorrowerId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Book>().HasOne(b => b.Author).WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId).OnDelete(DeleteBehavior.Restrict).IsRequired();

            modelBuilder.Entity<Book>().HasOne(b => b.Category).WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId).OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Book>().HasIndex(b => b.ISBN).IsUnique();
            modelBuilder.Entity<Borrower>().HasIndex(b => b.Email).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.Name).IsUnique();

            modelBuilder.Entity<Book>().Property(b => b.Title).IsRequired().HasMaxLength(200);
            modelBuilder.Entity<Book>().ToTable(b => b.HasCheckConstraint("CK_Book_PublicationYear", "\"PublicationYear\" > 1000"));
            modelBuilder.Entity<Borrower>().Property(b => b.RegistrationDate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Children's Books", Description = "Books for children and young adults" },
                new Category { Id = 2, Name = "Classics", Description = "Classic literature" },
                new Category { Id = 3, Name = "Mystery", Description = "Crime and thriller novels" }
            );

            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "Astrid Lindgren", Country = "Sweden", BirthYear = 1907 },
                new Author { Id = 2, Name = "Selma Lagerlöf", Country = "Sweden", BirthYear = 1858 },
                new Author { Id = 3, Name = "Stieg Larsson", Country = "Sweden", BirthYear = 1954 }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Pippi Longstocking", ISBN = "9789129688313", PublicationYear = 1945, AuthorId = 1, CategoryId = 1 },
                new Book { Id = 2, Title = "Ronia the Robber's Daughter", ISBN = "9789129697428", PublicationYear = 1981, AuthorId = 1, CategoryId = 1 },
                new Book { Id = 3, Title = "The Wonderful Adventures of Nils", ISBN = "9789174290394", PublicationYear = 1906, AuthorId = 2, CategoryId = 2 },
                new Book { Id = 4, Title = "The Girl with the Dragon Tattoo", ISBN = "9789113013428", PublicationYear = 2005, AuthorId = 3, CategoryId = 3 },
                new Book { Id = 5, Title = "The Girl Who Played with Fire", ISBN = "9789113015774", PublicationYear = 2006, AuthorId = 3, CategoryId = 3 }
            );

            modelBuilder.Entity<Borrower>().HasData(
                new Borrower { Id = 1, Name = "Anna Andersson", Email = "anna.andersson@example.com", Phone = "070-1234567", RegistrationDate = new DateTime(2023, 1, 15) },
                new Borrower { Id = 2, Name = "Erik Eriksson", Email = "erik.eriksson@example.com", Phone = "070-7654321", RegistrationDate = new DateTime(2023, 3, 22) },
                new Borrower { Id = 3, Name = "Maria Svensson", Email = "maria.svensson@example.com", RegistrationDate = new DateTime(2023, 6, 10) }
            );

            modelBuilder.Entity<BookBorrower>().HasData(
                new BookBorrower { BookId = 1, BorrowerId = 1, BorrowDate = new DateTime(2024, 1, 10), ReturnDate = new DateTime(2024, 1, 24) },
                new BookBorrower { BookId = 3, BorrowerId = 2, BorrowDate = new DateTime(2024, 1, 15), ReturnDate = null },
                new BookBorrower { BookId = 4, BorrowerId = 3, BorrowDate = new DateTime(2024, 1, 20), ReturnDate = new DateTime(2024, 2, 3) }
            );
        }
    }
}