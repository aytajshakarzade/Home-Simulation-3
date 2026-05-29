using Home_Simulation_3.Areas.Admin.ViewModels.Position;
using Home_Simulation_3.DAL.Contexts;
using Home_Simulation_3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Home_Simulation_3.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _db;

        public PositionController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Position> position = await _db.Positions
                .ToListAsync();
            return View(position);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePositionVM positionVM)
        {
            if (!ModelState.IsValid) return View(positionVM);
            Position position = new Position()
            {
                Name = positionVM.Name,
            };
            await _db.Positions.AddAsync(position);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");

        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            Position position = await _db.Positions.FindAsync(id);
            if (position == null) return NotFound();
            position.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id is null) return NotFound();
            Position position = await _db.Positions.FindAsync(id);
            if (position == null) return NotFound();
            position.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return NotFound();
            Position position = await _db.Positions.FindAsync(id);
            if (position == null) return NotFound();
            UpdatePositionVM positionvm = new UpdatePositionVM()
            {
                Id = position.Id,
                Name = position.Name,
            };
            return View(positionvm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdatePositionVM positionVM)
        {
            if (!ModelState.IsValid) return View(positionVM);
            Position? oldposition = await _db.Positions
                .FindAsync(positionVM.Id);
            if (oldposition is null) return NotFound();
            oldposition.Name = positionVM.Name;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

    }
}
