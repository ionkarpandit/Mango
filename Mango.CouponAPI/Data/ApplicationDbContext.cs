using Mango.CouponAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Mango.CouponAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Coupon> Coupons { get; set; }  // DbSet for the Coupon entity/Table (creation of table)

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coupon>().HasData(
                new Coupon
                {
                    CouponId = 1,
                    CouponCode = "10OFF",
                    DiscountAmmount = 10,
                    MinAmmount = 20
                },
                new Coupon
                {
                    CouponId = 2,
                    CouponCode = "20OFF",
                    DiscountAmmount = 20.0,
                    MinAmmount = 50
                }
            );
        }

    }
}
