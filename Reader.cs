using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementAPI.Models
{
    public class Reader
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Reader Name is required.")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address format.")]
        public string Email { get; set; }

        // This fulfills the "reader demographics" feature for reports
        [Required]
        public DateTime DateOfBirth { get; set; }

        [Phone(ErrorMessage = "Invalid Phone Number format.")]
        public string PhoneNumber { get; set; }
    }
}
