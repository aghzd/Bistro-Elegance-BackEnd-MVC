namespace Bistro_Elegance_BackEnd.Models
{
    public class SliderDescription : BaseEntity 
    {
        public string Name { get; set; }
        public int SliderId { get; set; }
        public Slider Slider { get; set; }
    }
}