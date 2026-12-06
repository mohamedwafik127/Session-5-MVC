using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels.Sessions;

namespace WebApplication1.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }

        public async Task<IActionResult> Index()
        {
            var sessions = await sessionService.GetAllSessionsAsync();
            return View(sessions);
        }

        public async Task<IActionResult> Details(int id)
        {
            var session = await sessionService.GetSessionAsync(id);
            if (session == null)
                return NotFound();

            return View(session);
        }

        public async Task<IActionResult> Create()
        {
            var model = new CreateSessionViewModel
            {
                Trainers = await sessionService.GetTrainerOptionsAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model)
        {
            if (ModelState.IsValid)
            {
                var error = await sessionService.CreateSessionAsync(model);
                if (error == null)
                {
                    TempData["SuccessMessage"] = "Session scheduled successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", error);
            }

            model.Trainers = await sessionService.GetTrainerOptionsAsync();
            return View(model);
        }


        public async Task<IActionResult> Edit(int id)
        {
            var model = await sessionService.GetSessionForEditAsync(id);
            if (model == null)
            {
                TempData["ErrorMessage"] = "This session can't be edited: it doesn't exist or it has already started.";
                return RedirectToAction(nameof(Index));
            }

            model.Trainers = await sessionService.GetTrainerOptionsAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model)
        {
            if (id != model.ID)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var error = await sessionService.UpdateSessionAsync(id, model);
                if (error == null)
                {
                    TempData["SuccessMessage"] = "Session updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", error);
            }

            model.Trainers = await sessionService.GetTrainerOptionsAsync();
            return View(model);
        }


        public async Task<IActionResult> Delete(int id)
        {
            var session = await sessionService.GetSessionAsync(id);
            if (session == null)
                return NotFound();

            if (session.Status != "Upcoming")
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be deleted.";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var error = await sessionService.DeleteSessionAsync(id);
            if (error != null)
                TempData["ErrorMessage"] = error;
            else
                TempData["SuccessMessage"] = "Session deleted.";

            return RedirectToAction(nameof(Index));
        }
    }
}
