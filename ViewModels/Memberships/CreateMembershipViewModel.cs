using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels.Memberships
{
    public class CreateMembershipViewModel
    {
        [Required(ErrorMessage = "Choose a member.")]
        [Display(Name = "Member")]
        public int? MemberID { get; set; }

        [Required(ErrorMessage = "Choose a plan.")]
        [Display(Name = "Plan")]
        public int? PlanID { get; set; }

        [Display(Name = "Start Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? StartDate { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> Members { get; set; } = new List<SelectListItem>();

        [ValidateNever]
        public IEnumerable<SelectListItem> Plans { get; set; } = new List<SelectListItem>();
    }
}
