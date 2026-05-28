using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_1.Areas.Admin.ViewModels.Position
{
    public record CreatePositionVM
    {
        [Required(ErrorMessage ="Name is required...")]
        [StringLength(50,ErrorMessage ="Name can contain max 50 charachters...")]
        [MinLength(2,ErrorMessage ="Name can contain min 2 charachters...")]
        public string Name { get; set; }
    }
}
