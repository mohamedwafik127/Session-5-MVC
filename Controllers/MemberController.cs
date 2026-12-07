using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels.Member;

namespace WebApplication1.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;
        private readonly IAttachmentService attachmentService;

        public MemberController(IMemberService memberService, IAttachmentService attachmentService)
        {
            this.memberService = memberService;
            this.attachmentService = attachmentService;
        }

        public async Task<IActionResult> Index()
        {
            var members = await memberService.GetAllMembersAsync();
            return View(members);
        }

        public IActionResult Create()
        {
            return View(new MemberViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MemberViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var error = await memberService.CreateMemberAsync(model);
            if (error != null)
            {
                ModelState.AddModelError("", error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Member registered successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var member = await memberService.GetMemberByIdAsync(id);
            if (member == null)
                return NotFound();

            return View(member);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await memberService.GetMemberForEditAsync(id);
            if (model == null)
                return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel model)
        {
            if (id != model.ID)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var error = await memberService.UpdateMemberAsync(id, model);
            if (error != null)
            {
                ModelState.AddModelError("", error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var member = await memberService.GetMemberByIdAsync(id);
            if (member == null)
                return NotFound();

            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var error = await memberService.DeleteMemberAsync(id);
            if (error != null)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Member deleted.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Picture(string name)
        {
            var file = attachmentService.GetFile(name, PhotoFolders.Members);
            if (file == null)
                return NotFound();

            return File(file.Value.Stream, file.Value.ContentType);
        }
    }
}