using GymProject.Context;
using GymProject.Entites;
using GymProject.Repositories.Classes;
using GymProject.Repositories.Interfaces;
using GymProject.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymProject.Controllers
{
    
    public class PlanController : Controller
    {

        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        //Dependency Injection Container
        public PlanController(IPlanRepository planRepo , IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetAllAsync();
            //Cast from Plan to PlanViewModel
            var PlanVM = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });


            return View(PlanVM);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);

            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Cannot Update plan!";
                return RedirectToAction(nameof(Index));
            }
            // you can not update Plan Already has Active Memberships
            // so you want to get the memberships => (Has membership or not?)
            var HasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasMemberships)
            {
                return RedirectToAction(nameof(Index));
            }


            //Mapping from Plan to EditPlanViewModel
            EditPlanViewModel PlanVm = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays

            };


            return View(PlanVm);

        }

        [HttpPost]
        public async Task<IActionResult> Edit( int id , EditPlanViewModel plan , CancellationToken ct)
        {
            //Get plan from database
            var planDb = await planRepo.GetByIdAsync(id);

            if (planDb is null || !planDb.IsActive)
            {
                TempData["ErrorMessage"] = "Cannot Update Plan!";
                return RedirectToAction(nameof(Index));
            }


            var HasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasMemberships)
            {
                TempData["ErrorMessage"] = "Cannot Update Plan!";
                return RedirectToAction(nameof(Index));
            }

            
            //assign the values from the view model to the entity
            planDb.Price = plan.Price;
            planDb.Description = plan.Description;
            planDb.DurationDays = plan.DurationDays;
            planDb.UpdatedAt = DateTime.Now;
            //Ready to Update 
            //Manual Mapping
            //Update Local [Application]
            // if you Want to Apply Update on DataBase -> SaveChanges() -> DbContext

            var result = await planRepo.UpdateAsync(ct);

            if(result > 0)
            {
                //success message
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            // Modal Error 
            ModelState.AddModelError(string.Empty, "Failed to Update Plan , Try Again Later...");
            return View(plan);

        }
    }
}


//ModelState.AddModelError(String.Empty, "Message") -> asp-Validation-summary="modelonly"
//asp-validation-for="PropertyName"