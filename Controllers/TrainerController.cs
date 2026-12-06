using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels.Trainers;

namespace WebApplication1.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            this.trainerService = trainerService;
        }

        public async Task<IActionResult> Index()
        {
            var trainers = await trainerService.GetAllTrainersAsync();
            return View(trainers);
        }

        public IActionResult Create()
        {
            return View(new TrainerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var error = await trainerService.CreateTrainerAsync(model);
            if (error != null)
            {
                ModelState.AddModelError("", error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer registered successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
