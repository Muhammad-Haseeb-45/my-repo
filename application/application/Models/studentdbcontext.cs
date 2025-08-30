using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace application.Models
{
    public class studentdbcontext: DbContext
    {
        public studentdbcontext(DbContextOptions<studentdbcontext> Options):base(Options) { 
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<userTBL> Users { get; set; }
    }
}
