using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using The_End.Models;
using The_End.ViewModels;

namespace The_End.Data
{
    public class ApplicationDbContext:IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options)
            : base(options) 
        {
        
        }
        public DbSet<Doctor> doctors {  get; set; }
        public DbSet<Appointment>appointments { get; set; }
        public DbSet<Cart> carts { get; set; }

        //==================================

        public ApplicationDbContext() 
        {
        
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("server=.;Initial Catalog=End507;Integrated Security=True;TrustServerCertificate=True");
        }
        public DbSet<The_End.ViewModels.ApplicationUserVM> ApplicationUserVM { get; set; } = default!;
        public DbSet<The_End.ViewModels.LoginVM> LoginVM { get; set; } = default!;
    }
}
