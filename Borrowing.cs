using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementAPI.Models
{
    public class Borrowing
    {
        public int Id { get; set; }

        // Tracks which book is being borrowed
        [Required]
        public int BookId { get; set; }

        // Tracks which reader is borrowing the book
        [Required]
        public int ReaderId { get; set; }

        // Tracks the borrow dates as required by the features
        [Required]
        public DateTime BorrowDate { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        // This has a "?" after DateTime because a book might not be returned yet (it can be null)
        public DateTime? ReturnDate { get; set; }

        // Used for the automatic overdue charges feature
        [Range(0, 9999.99, ErrorMessage = "Overdue charge cannot be negative.")]
        public decimal OverdueCharge { get; set; }
    }
}