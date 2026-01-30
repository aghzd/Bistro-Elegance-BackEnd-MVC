using Bistro_Elegance_BackEnd.Data;
using Bistro_Elegance_BackEnd.Services.Interfaces;
using Bistro_Elegance_BackEnd.ViewModels.Slider;
using Microsoft.EntityFrameworkCore;

namespace Bistro_Elegance_BackEnd.Services
{
    public class SliderService : ISliderService
    {
        private readonly AppDbContext _context;
        public SliderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<SliderVM>> GetAllAsync()
        {
            return await _context.Sliders.Select(s => new SliderVM
            {
                Title = s.Title,
                ButtonText = s.ButtonText
            }).ToListAsync();
        }
    }
}