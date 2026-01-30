using Bistro_Elegance_BackEnd.Services.Interfaces;
using Bistro_Elegance_BackEnd.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Bistro_Elegance_BackEnd.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISliderService _sliderService;
        public HomeController(ISliderService sliderService)
        {
            _sliderService = sliderService;
        }
        public async Task<IActionResult> Index()
        {
            var sliders = await _sliderService.GetAllAsync();
            var result = new HomeVm
            {
                Sliders = sliders
            };
            return View(result);
        }
    }
}