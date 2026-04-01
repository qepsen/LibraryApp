using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Borrower
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name must be provided")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Phone { get; set; }

        public DateTime RegistrationDate { get; set; }

        public ICollection<BookBorrower> BookBorrowers { get; set; } = new List<BookBorrower>();
    }
}
