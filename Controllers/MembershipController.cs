using GymProject.Services.Interfaces;
using GymProject.ViewModels.Membership;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace GymProject.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            this.membershipService = membershipService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var Membership = await membershipService.GetAllMembershipAsync(ct);
            return View(Membership);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(await membershipService.GetMemberDropDownAsync(ct) , "Id" , "Name");
            ViewBag.Plans = new SelectList(await membershipService.GetPlanDropDownAsync(ct), "Id" , "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel createMembership , CancellationToken ct =default)
        {
            if (ModelState.IsValid)
            {
                var result = await membershipService.CreateMembershipAsync(createMembership, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfully";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Cannot Create This Membership");
            }
            return View(createMembership);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id , CancellationToken ct = default)
        {
            var result = await membershipService.CancelMembershipAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership Cancelled Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Cancel Membership";
            }
                return RedirectToAction(nameof(Index));
        }
    }
}
