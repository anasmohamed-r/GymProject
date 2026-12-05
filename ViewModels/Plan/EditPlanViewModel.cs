using System.ComponentModel.DataAnnotations;

namespace GymProject.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }

        [Required(ErrorMessage ="Description Is Required")] //Client Side Vaildation
        public string Description { get; set; }

        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
        [Range(1 , 356)]
        public int DurationDays { get; set; }

    }
}
