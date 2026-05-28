using Home_Simulation_1.Models.Base;

namespace Home_Simulation_1.Models
{
    public class Position:BaseEntity
    {
        public string Name { get; set; }
        public List<Employee> Employees { get; set; }
    }
}
