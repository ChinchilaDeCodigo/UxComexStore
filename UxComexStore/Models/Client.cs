using System;
using System.ComponentModel.DataAnnotations;

namespace UxComexStore.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Field required")]
        [StringLength(255, ErrorMessage = "Maximum 255 characters allowed")]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(150, ErrorMessage = "Maximum 150 characters allowed")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(15, ErrorMessage = "Maximum 15 characters allowed")]
        public string? Phone { get; set; }

        public DateTime RegisterDate { get; set; }


        // Tests/ClientTests.cs uses the following methods
        public bool IsValid() 
        {
            return !string.IsNullOrWhiteSpace(Name) && Email.Contains("@");
        }
    }
}
