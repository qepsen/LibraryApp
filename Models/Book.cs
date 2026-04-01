using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title must be provided")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(13)]
        public string ISBN { get; set; } = string.Empty;

        public int PublicationYear { get; set; }

        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<BookBorrower> BookBorrowers { get; set; } = new List<BookBorrower>();
    }
}
