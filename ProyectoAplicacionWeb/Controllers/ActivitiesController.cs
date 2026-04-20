using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Filters;
namespace ProyectoAplicacionWeb.Controllers
{
    [RequireAdmin]
    public class ActivitiesController : Controller
    {
        private readonly LitSurfContext _context;

        public ActivitiesController(LitSurfContext context)
        {
            _context = context;
        }
        private void CargarSelectLists(Activity? activity = null)
        {
            ViewData["BookId"] = new SelectList(
                _context.Books, "BookId", "BookName", activity?.BookId);
            ViewData["UserId"] = new SelectList(
                _context.Users, "UserId", "Username", activity?.UserId);
        }
        // GET: Activities
        public async Task<IActionResult> Index()
        {
            var activities = await _context.Activities
                .Select(a => new ActivityDTO
                {
                    ActivityId = a.ActivityId,
                    BookName = a.Book.BookName,
                    Username = a.User.Username,
                    ActionType = a.ActionType,
                    ActionDate = a.ActionDate
                })
                .ToListAsync();
            return View(activities);
        }

        // GET: Activities/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var activity = await _context.Activities
                .Include(a => a.Book)
                .Include(a => a.User)
                .FirstOrDefaultAsync(m => m.ActivityId == id);

            if (activity == null) return NotFound();

            return View(activity);
        }

        // GET: Activities/Create
        public IActionResult Create()
        {
            CargarSelectLists();
            return View();
        }

        // POST: Activities/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ActivityId,UserId,BookId,ActionType,ActionDate")]
            Activity activity)
        {
            ModelState.Remove("User");
            ModelState.Remove("Book");

            if (ModelState.IsValid)
            {
                try
                {
                    activity.ActionDate = DateTime.Now;
                    _context.Add(activity);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Actividad registrada exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("",
                        $"Error al guardar: {ex.InnerException?.Message}");
                }
            }

            CargarSelectLists(activity);
            return View(activity);
        }

        // GET: Activities/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var activity = await _context.Activities.FindAsync(id);
            if (activity == null) return NotFound();

            CargarSelectLists(activity);
            return View(activity);
        }

        // POST: Activities/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ActivityId,UserId,BookId,ActionType,ActionDate")]
            Activity activity)
        {
            if (id != activity.ActivityId) return NotFound();

            ModelState.Remove("User");
            ModelState.Remove("Book");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(activity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ActivityExists(activity.ActivityId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(activity);
            return View(activity);
        }

        // GET: Activities/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var activity = await _context.Activities
                .Include(a => a.Book)
                .Include(a => a.User)
                .FirstOrDefaultAsync(m => m.ActivityId == id);

            if (activity == null) return NotFound();

            return View(activity);
        }

        // POST: Activities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var activity = await _context.Activities.FindAsync(id);
            if (activity != null)
                _context.Activities.Remove(activity);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        private bool ActivityExists(int id)
        {
            return _context.Activities.Any(e => e.ActivityId == id);
        }
    }
}
