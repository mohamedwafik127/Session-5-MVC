using System.ComponentModel.DataAnnotations;
using WebApplication1.Models;

namespace WebApplication1.ViewModels.Trainers
{
    public class TrainerViewModel
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = "Name can't be longer than 50 characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 characters.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone is required.")]
        [RegularExpression("^01[0125][0-9]{8}$",
            ErrorMessage = "Enter a valid Egyptian number: 010, 011, 012 or 015 followed by 8 digits.")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Select a gender.")]
        public Gender? Gender { get; set; }

        [Required(ErrorMessage = "Specialty is required.")]
        [StringLength(50, ErrorMessage = "Specialty can't be longer than 50 characters.")]
        public string Specialty { get; set; } = null!;

        [Range(1, 999, ErrorMessage = "Enter a valid building number.")]
        [Display(Name = "Building #")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required.")]
        [StringLength(100, ErrorMessage = "Street can't be longer than 100 characters.")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage = "City is required.")]
        [StringLength(50, ErrorMessage = "City can't be longer than 50 characters.")]
        public string City { get; set; } = null!;

        [Display(Name = "Hire Date")]
        public DateTime HireDate { get; set; }
    }
}
