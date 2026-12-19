using GymProject.Services.Interfaces;
using GymProject.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymProject.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;
        private readonly IAttachmentService attachmentService;

        public MemberController(IMemberService MemberService , IAttachmentService attachmentService)
        {
            memberService = MemberService;
            this.attachmentService = attachmentService;
        }
        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var member = await memberService.GetAllMemberAsync(ct);
            return View(member);
        }

        public async Task<IActionResult> Details(int id , CancellationToken ct =default)
        {
            var member = await memberService.GetMemberDetailsAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = $"Member Is Not Found...";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        // Show Member Registration Form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember , CancellationToken ct =default)
        {
            //Check ModelState
            if (!ModelState.IsValid)
            {
                return View(newMember);
            }
            //Create Member
            var result = await memberService.AddAsync(newMember, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty , "Cannot Create Member");
                return View(newMember);
            }
            else
            {
                TempData["SuccessMessage"] = "Member Created Successfully";
                return RedirectToAction(nameof(Index));
            }

               

        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
           var member = await memberService.GetMemberToUpdateAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = $"Member Is Not Found...";
                return RedirectToAction(nameof(Index));
            }
            else { 
            
                    return View(member);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateViewModel updateMember, CancellationToken ct = default)
        {


            if (!ModelState.IsValid) return View(updateMember);

            var member = await memberService.UpdateMemberAsync(id ,updateMember, ct);

            if (!member)
            {
                ModelState.AddModelError(string.Empty, "Cannot Update Member");
                return View(updateMember);
            }
            else
            {
                TempData["SuccessMessage"] = "Member Updated Successfully";
                return RedirectToAction(nameof(Index));

            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberVm = await memberService.GetMemberDetailsAsync(id, ct);
            if (memberVm is null)
            {
                TempData["ErrorMessage"] = "Member Is Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(memberVm);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id , CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Is Not Found";
            }
            return RedirectToAction(nameof(Index)); 
        }

        [HttpGet]
        public async Task<IActionResult> Picture(int id , CancellationToken ct = default)
        {
            var photo = await memberService.GetMemberPhotoAsync(id, ct);

            if (string.IsNullOrEmpty(photo)) return NotFound();

            // if the photo Exists in The DB it Exists in the application

            var file = attachmentService.GetFile(photo, "MembersPhoto");

            if (file is null) return NotFound();

            return File(file.Value.stream , file.Value.contentType);

        }
    }
}

//IMemberRepository -> MemberRepository inject DbContext -> IMemberService -> MemberService inject IMemberRepository -> MemberController inject IMemberService
