using Bistro_Elegance_BackEnd.ViewModels.Slider;

namespace Bistro_Elegance_BackEnd.Services.Interfaces
{
    public interface ISliderService
    {
        public Task<IEnumerable<SliderVM>> GetAllAsync();
    }
}