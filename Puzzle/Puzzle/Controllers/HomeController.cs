using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Puzzle.Data;
using Puzzle.Models;
using Puzzle.ViewModels;


namespace Puzzle.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
            
        }

        public IActionResult Index()
        {
            Slider sliders = _context.Sliders.FirstOrDefault();
            List<SliderInfo> sliderInfo = _context.SliderInfos.ToList();

            HomeVM model = new HomeVM
            {
                Sliders = sliders,
                SliderInfo = sliderInfo
            };




            return View(model);
        }

      
    }
}
