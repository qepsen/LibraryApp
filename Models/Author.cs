using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name must be provided")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Country { get; set; }

        public int? BirthYear { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}