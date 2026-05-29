using Home_Simulation_3.Areas.Admin.ViewModels.Employee;
using Home_Simulation_3.DAL.Contexts;
using Home_Simulation_3.Models;
using Home_Simulation_3.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Home_Simulation_3.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public EmployeeController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Employee> Employee = await _db.Employees
                .Include(e => e.Position)
                .ToListAsync();
            return View(Employee);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeVM EmployeeVM)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();

            if (EmployeeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View(EmployeeVM);
            }

            if (!EmployeeVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View(EmployeeVM);
            }

            if (EmployeeVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "File cannot exceed 2MB");
                return View(EmployeeVM);
            }

            if (!ModelState.IsValid)
                return View(EmployeeVM);

            Employee employee = new Employee()
            {
                Name = EmployeeVM.Name,
                Surname = EmployeeVM.Surname,
                PositionId = EmployeeVM.PositionId,
                ImageUrl = EmployeeVM.ImageFile.SaveImage(_env, "uploads/employees")
            };

            await _db.Employees.AddAsync(employee);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            Employee Employee = await _db.Employees.FindAsync(id);
            if (Employee == null) return NotFound();
            Employee.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id is null) return NotFound();
            Employee Employee = await _db.Employees.FindAsync(id);
            if (Employee == null) return NotFound();
            Employee.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            if (id is null) return NotFound();
            Employee? Employee = await _db.Employees
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (Employee == null) return NotFound();
            UpdateEmployeeVM Employeevm = new UpdateEmployeeVM()
            {
                Name = Employee.Name,
                Surname = Employee.Surname,
                PositionId = Employee.PositionId,
                ImageUrl = Employee.ImageUrl
            };
            return View(Employeevm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateEmployeeVM EmployeeVM)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            if (EmployeeVM.ImageFile is null)
            {
                ModelState.AddModelError("Image", "Image is required");
                return View(EmployeeVM);
            }
            if (!EmployeeVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("Image", "File must be an image");
                return View(EmployeeVM);
            }
            if (EmployeeVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("Image", "File cannot be exceed 2Mb");
                return View(EmployeeVM);
            }
            if (!ModelState.IsValid) return View(EmployeeVM);

            Employee oldemployee = await _db.Employees.FindAsync(EmployeeVM.Id);

            if (oldemployee == null) return NotFound();

            oldemployee.Name = EmployeeVM.Name;
            oldemployee.Surname = EmployeeVM.Surname;
            oldemployee.PositionId = EmployeeVM.PositionId;
            if (EmployeeVM.ImageFile is not null)
            {
                oldemployee.ImageUrl = EmployeeVM.ImageFile.SaveImage(_env, "uploads/employees");
            }
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

    }
}
