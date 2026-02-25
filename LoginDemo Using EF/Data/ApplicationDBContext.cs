using LoginDemo_Using_EF.Models;
using Microsoft.EntityFrameworkCore;

namespace LoginDemo_Using_EF.Data
{
    public class ApplicationDBContext:DbContext
    {

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> op):base(op)
        {
            
        }



        public DbSet<Login> Login { get; set; }

        public DbSet<Register> Register { get; set; }


    }
}
