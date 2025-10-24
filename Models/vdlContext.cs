using Microsoft.EntityFrameworkCore;
namespace VuDucLong_231230830_de01.Models

{
    public class vdlContext : DbContext
    {
        public vdlContext (DbContextOptions<vdlContext> options): base(options)
        {
        }
    }
}
