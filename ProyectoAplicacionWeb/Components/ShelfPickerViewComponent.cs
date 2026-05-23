using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.LitSurf;

namespace ProyectoAplicacionWeb.Components
{
    public class ShelfPickerViewComponent : ViewComponent
    {
        private readonly LitSurfContext _context;

        public ShelfPickerViewComponent(LitSurfContext context) => _context = context;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (!int.TryParse(HttpContext.Session.GetString("UserId"), out int uid))
                return View(new List<Shelf>());

            var shelves = await _context.Shelves
                .Where(s => s.UserId == uid)
                .OrderBy(s => s.CreatedAt)
                .ToListAsync();

            return View(shelves);
        }
    }
}
