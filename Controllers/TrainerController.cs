using GymProject.Services.Interfaces;
using GymProject.ViewModels.Trainer;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;

namespace GymProject.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerServices trainerServices;

        public TrainerController(ITrainerServices trainerServices)
        {
            this.trainerServices = trainerServices;
        }
        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var Trainers = await trainerServices.GetAllTrainerAsync(ct);

            return View(Trainers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel newTrainer , CancellationToken ct =default)
        {

            if (!ModelState.IsValid)
            {
                return View(newTrainer);
            }



            var Trainer = await trainerServices.AddAsync(newTrainer , ct);

            if (!Trainer)
            {
                TempData["ErrorMessage"] = "Cannot Create Trainer";
                return View(newTrainer);
            }
            else
            {
                TempData["SuccessMessage"] = "Trainer Created Successfully";
                    return RedirectToAction(nameof(Index));
            }
               
        }

        public async Task<IActionResult> Details(int id , CancellationToken ct =default)
        {
            var Trainer = await trainerServices.GetTrainerDetailsAsync(id, ct);

            if(Trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Is Not Found..";
                return RedirectToAction(nameof(Index));
            }

            return View(Trainer);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var trainer = await trainerServices.GetTrainerToUpdateAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer is not found ...";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id,UpdateTrainerViewModel updateMember , CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(updateMember);

          var result =  await trainerServices.UpdateTrainerAsync(id, updateMember, ct);

            if (!result)
            {
                TempData["SuccessMessage"] = "Cannot Update Trainer";
                return View(updateMember);
            }
            else
            {
                TempData["SeuccessMessage"] = " Trainer Updated Successfully";
                return RedirectToAction(nameof(Index));
            }



               
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id ,CancellationToken ct = default)
        {

            var trainerVm = await trainerServices.GetTrainerDetailsAsync(id, ct);

            if (trainerVm is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainerVm);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id , CancellationToken ct = default)
        {
            var result = await trainerServices.DeleteAsync(id, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Deleted Seccessfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Delete Trainer";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
