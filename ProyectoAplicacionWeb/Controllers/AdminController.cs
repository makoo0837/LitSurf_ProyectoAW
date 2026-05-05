using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Filters;
using ProyectoAplicacionWeb.Models.LitSurf;
using ProyectoAplicacionWeb.Repositories.Interfaces;

namespace ProyectoAplicacionWeb.Controllers
{
    [RequireLogin]
    [RequireAdmin]
    public class AdminController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IReviewRepository _reviewRepository;
        private readonly IShelfRepository _shelfRepository;

        public AdminController(IUserRepository userRepository, IBookRepository bookRepository,IReviewRepository reviewRepository, IShelfRepository shelfRepository)
        {
            _userRepository = userRepository;
            _bookRepository = bookRepository;
            _reviewRepository = reviewRepository;
            _shelfRepository = shelfRepository;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalUsers = (await _userRepository.GetAllAsync()).Count();
            ViewBag.TotalBooks = (await _bookRepository.GetAllAsync()).Count();
            ViewBag.TotalReviews = (await _reviewRepository.GetAllAsync()).Count();
            ViewBag.TotalShelves = (await _shelfRepository.GetAllAsync()).Count();
            return View();
        }
    }
}