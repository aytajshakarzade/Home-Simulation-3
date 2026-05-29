using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_3.Areas.Admin.ViewModels.Employee
{
    public class UpdateEmployeeVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required...")]
        [StringLength(50, ErrorMessage = "Name can contain max 50 charachters...")]
        [MinLength(2, ErrorMessage = "Name can contain min 2 charachters...")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Surname is required...")]
        [StringLength(50, ErrorMessage = "Surname can contain max 50 charachters...")]
        [MinLength(2, ErrorMessage = "Surname can contain min 2 charachters...")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "PositionId is required")]

        public int PositionId { get; set; }
        [Required(ErrorMessage = "ImageFile is required")]

        public IFormFile? ImageFile { get; set; }
        public string? ImageUrl { get; set; }
    }
}
