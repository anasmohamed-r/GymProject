using GymProject.Entites;
using System.ComponentModel.DataAnnotations;

namespace GymProject.ViewModels.Member
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage ="Member Photo is required")]
        public IFormFile PhotoFile { get; set; }
        public int Id { get; set; }

        [Required(ErrorMessage = "Name Is Required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name Must Be Between 3 and 50 Characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name Must Contain Only Letters and Spaces")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email Is Required")]
        [StringLength(100, ErrorMessage = "Email Must Be Less Than 100 Characters")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone Is Required")]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "Phone Must Be Between 10 and 15 Characters")]
        [RegularExpression(@"^\+?\d{10,15}$", ErrorMessage = "Phone Must Be A Valid Phone Number")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Date of Birth Is Required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }


        [Required(ErrorMessage = "Gender Is Required")]
        [Display(Name = "Gender")]
        [EnumDataType(typeof(Gender) , ErrorMessage = "Gender Is Required")]
        public Gender Gender { get; set; }


        [Required(ErrorMessage = "Building Number Is Required")]
        [Range(1, 9000, ErrorMessage = "Building Number Must Be A Positive Number")]
        [Display(Name = " Building Number")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage ="City Is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "City Must Be Between 2 and 50 Characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City Must Contain Only Letters and Spaces")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage ="Street Is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Street Must Be Between 2 and 50 Characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street Must Contain Letters , Numbers and Spaces")]
        public string Street { get; set; } = default!;
    }
}
