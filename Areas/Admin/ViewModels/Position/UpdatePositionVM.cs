using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_3.Areas.Admin.ViewModels.Position
{
    public record UpdatePositionVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required...")]
        [StringLength(50, ErrorMessage = "Name can contain max 50 charachters...")]
        [MinLength(2, ErrorMessage = "Name can contain min 2 charachters...")]
        public string Name { get; set; }
    }
}
