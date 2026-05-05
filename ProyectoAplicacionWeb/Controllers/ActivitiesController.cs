using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Filters;
using ProyectoAplicacionWeb.Models.DTO;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Services.Interfaces;
namespace ProyectoAplicacionWeb.Controllers
{
    [RequireAdmin]
    public class ActivitiesController : Controller
    {
        private readonly LitSurfContext _context;
        private readonly IActivityService _activityService;

        public ActivitiesController(IActivityService activityService, LitSurfContext context)
        {
            _activityService = activityService;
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
            var activities = await _activityService.GetAllActivitiesAsync();
            return View(activities);
        }

        // GET: Activities/Details/5

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var activity = await _activityService.GetByIdAsync(id.Value);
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
        public async Task<IActionResult> Create([Bind("ActivityId,UserId,BookId,ActionType")] Activity activity)
        {
            ModelState.Remove("User");
            ModelState.Remove("Book");

            if (ModelState.IsValid)
            {
                await _activityService.RegisterActivityAsync(activity);
                TempData["Success"] = "Actividad registrada exitosamente";
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(activity);
            return View(activity);
        }

        // GET: Activities/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var activity = await _activityService.GetByIdAsync(id.Value);
            if (activity == null) return NotFound();

            CargarSelectLists(activity);
            return View(activity);
        }

        // POST: Activities/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ActivityId,UserId,BookId,ActionType,ActionDate")] Activity activity)
        {
            if (id != activity.ActivityId) return NotFound();

            ModelState.Remove("User");
            ModelState.Remove("Book");

            if (ModelState.IsValid)
            {
                await _activityService.UpdateActivityAsync(activity);
                TempData["Success"] = "Actividad actualizada exitosamente";
                return RedirectToAction(nameof(Index));
            }

            CargarSelectLists(activity);
            return View(activity);
        }


        // GET: Activities/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var activity = await _activityService.GetByIdAsync(id.Value);
            if (activity == null) return NotFound();

            return View(activity);
        }

        // POST: Activities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _activityService.DeleteActivityAsync(id);
            TempData["Success"] = "Actividad eliminada exitosamente";
            return RedirectToAction(nameof(Index));
        }

    }
}
