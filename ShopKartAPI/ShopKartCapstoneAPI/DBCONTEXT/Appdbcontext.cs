using Microsoft.EntityFrameworkCore;
using ShopKartCapstoneAPI.Models;
namespace ShopKartCapstoneAPI.DBCONTEXT
{
    public class Appdbcontext:DbContext
    {
        public Appdbcontext(DbContextOptions<Appdbcontext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Product>()
           .Property(p => p.Price)
           .HasColumnType("decimal(18,2)");

            builder.Entity<Cart>()
                .HasKey(c => c.CartId);

            builder.Entity<Cart>()
                .Property(c => c.CartId)
                .ValueGeneratedOnAdd();

            builder.Entity<CartItem>()
                .HasKey(ci => ci.CartItemId);

            builder.Entity<CartItem>()
                .Property(ci => ci.CartItemId)
                .ValueGeneratedOnAdd();

            builder.Entity<OrderItem>()
            .Property(p => p.UnitPrice)
            .HasColumnType("decimal(18,2)");

            builder.Entity<Order>()
            .Property(p => p.TotalPrice)
            .HasColumnType("decimal(18,2)");

            base.OnModelCreating(builder);
           
        }


        public DbSet<ProductCategory> ProductCategories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Cart> Carts { get; set; }

        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        //wishlist addon
        public DbSet<Wishlist> Wishlists { get; set; }

        public DbSet<WishlistItem> WishlistItems { get; set; }

        public DbSet<Location> Locations { get; set; }
    }
}
