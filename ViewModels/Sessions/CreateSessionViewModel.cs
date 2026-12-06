using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels.Sessions
{
    public class CreateSessionViewModel
    {
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description can't be longer than 500 characters.")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Select a trainer.")]
        [Display(Name = "Trainer")]
        public int? TrainerID { get; set; }

        [Required(ErrorMessage = "Capacity is required.")]
        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25.")]
        public int? Capacity { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        [Display(Name = "Start Date & Time")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [Display(Name = "End Date & Time")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? EndDate { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> Trainers { get; set; } = new List<SelectListItem>();
    }
}
