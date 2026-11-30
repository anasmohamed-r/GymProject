using GymProject.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymProject.Controllers
{
    
    public class PlanController : Controller
    {
        private GymDbContext Context = new GymDbContext();
        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index()
        {
            var plans = await Context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
