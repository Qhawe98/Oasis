using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using GameRentalAndTradeInSystem.Models.Payment;
using GameRentalAndTradeInSystem.Models.Points;
using GameRentalAndTradeInSystem.Models.Users;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace GameRentalAndTradeInSystem.Models
{

    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit https://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ContactNo { get; set; }
        public bool ConfirmedEmail { get; set; }

        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Assistant> Assistants { get; set; }
        public DbSet<Credits> Credits { get; set; }
        public DbSet<RegisterViewModel> RegisterViewModels { get; set; }

        //Payment
        public DbSet<CardPayment> CardPayments { get; set; }


        public System.Data.Entity.DbSet<GameRentalAndTradeInSystem.Models.Points.BuyPoint> BuyPoints { get; set; }

		public System.Data.Entity.DbSet<GameRentalAndTradeInSystem.Models.Points.PointPackage> PointPackages { get; set; }

		public System.Data.Entity.DbSet<GameRentalAndTradeInSystem.Models.Rent.Category> Categories { get; set; }

		public System.Data.Entity.DbSet<GameRentalAndTradeInSystem.Models.Rent.Games> Games { get; set; }

		public System.Data.Entity.DbSet<GameRentalAndTradeInSystem.Models.Rent.Rental> Rentals { get; set; }
	}
}