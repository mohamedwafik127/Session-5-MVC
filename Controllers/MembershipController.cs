using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels.Memberships;

namespace WebApplication1.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            this.membershipService = membershipService;
        }

        public async Task<IActionResult> Index()
        {
            var memberships = await membershipService.GetCurrentMembershipsAsync();
            return View(memberships);
        }

        public async Task<IActionResult> Create()
        {
            var model = new CreateMembershipViewModel
            {
                StartDate = DateTime.Today,
                Members = await membershipService.GetMemberOptionsAsync(),
                Plans = await membershipService.GetPlanOptionsAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model)
        {
            if (ModelState.IsValid)
            {
                var error = await membershipService.CreateMembershipAsync(model);
                if (error == null)
                {
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", error);
            }

            model.Members = await membershipService.GetMemberOptionsAsync();
            model.Plans = await membershipService.GetPlanOptionsAsync();
            return View(model);
        }
    }
}
