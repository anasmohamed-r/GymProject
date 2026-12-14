using System.ComponentModel.DataAnnotations;

namespace GymProject.ViewModels.Membership
{
    public class CreateMembershipViewModel
    {
        [Required(ErrorMessage ="Please Choose Plan")]
        [Display(Name ="Plan Name")]
        public int PlanId { get; set; }

        [Required(ErrorMessage = "Please Choose Member")]
        [Display(Name = "Member Name")]
        public int MemberId { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }
    }
}
