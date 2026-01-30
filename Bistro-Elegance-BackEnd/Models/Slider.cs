namespace Bistro_Elegance_BackEnd.Models
{
    public class Slider : BaseEntity
    {
        public string Title { get; set; }
        public string ButtonText { get; set; }
        public List<SliderDescription> SliderDescriptions { get; set; }
    }
}