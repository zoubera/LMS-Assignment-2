using System.ComponentModel.DataAnnotations;

namespace LibraryManagementAPI.Models 
{
    public class Book
    {
        // Every database entry needs a unique ID
        public int Id { get; set; }

        // [Required] means a book MUST have a title when being created
        [Required(ErrorMessage = "Book Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author name is required.")]
        [StringLength(100)]
        public string Author { get; set; }

        // Optional property: standard book identifier
        [StringLength(13)]
        public string ISBN { get; set; }

        // The LMS requirements state we must track book availability
        [Required]
        public bool IsAvailable { get; set; }
    }
}
