using Bistro_Elegance_BackEnd.Models;
using Microsoft.EntityFrameworkCore;

namespace Bistro_Elegance_BackEnd.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<SliderDescription> SliderDescriptions { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}