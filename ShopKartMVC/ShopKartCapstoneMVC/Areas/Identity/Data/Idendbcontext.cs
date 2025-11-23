using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopKartCapstoneMVC.Areas.Identity.Data;
using ShopKartCapstoneMVC.Models;

namespace ShopKartCapstoneMVC.Areas.Identity.Data;

public class Idendbcontext : IdentityDbContext<ApplicationUser,IdentityRole<int>,int>
{
    public Idendbcontext(DbContextOptions<Idendbcontext> options)
        : base(options)
    {
    }

  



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

        builder.Entity<WishlistItem>()
        .Property(p => p.UnitPrice)
        .HasColumnType("decimal(18,2)");

        //Seeding product categories
        builder.Entity<ProductCategory>().HasData(
          new ProductCategory { ProductCategoryId = 1, Name = "Daily Needs" },
          new ProductCategory { ProductCategoryId = 2, Name = "Grocery" },
          new ProductCategory { ProductCategoryId = 3, Name = "Fashion" },
          new ProductCategory { ProductCategoryId = 4, Name = "Sports" }
           );

        builder.Entity<Location>().HasData(
             new Location { LocationName = "Chennai", Address = "12A, Anna Salai", PhoneNumber = "044-12345678" },
             new Location { LocationName = "Mumbai", Address = "20, Bandra Kurla Complex", PhoneNumber = "022-98765432" },
             new Location { LocationName = "Delhi", Address = "15, Connaught Place", PhoneNumber = "011-55556666" },
             new Location { LocationName = "Kolkata", Address = "8, Park Street", PhoneNumber = "033-78901234" },
             new Location { LocationName = "Bangalore", Address = "30, MG Road", PhoneNumber = "080-23456789" },
             new Location { LocationName = "Hyderabad", Address = "10, Banjara Hills", PhoneNumber = "040-11112222" },
             new Location { LocationName = "Pune", Address = "5, Koregaon Park", PhoneNumber = "020-33334444" },
             new Location { LocationName = "Ahmedabad", Address = "25, Ashram Road", PhoneNumber = "079-55557777" },
             new Location { LocationName = "Jaipur", Address = "18, MI Road", PhoneNumber = "0141-88889999" },
             new Location { LocationName = "Lucknow", Address = "7, Hazratganj", PhoneNumber = "0522-99990000" }
            );

        //Seeding products
        builder.Entity<Product>().HasData(

        new Product
        {
            ProductId = 11,
            Name = "Tide Detergent",
            Description = "Tide Plus Double Power has STAIN MAGNETS which remove the toughest of stains to give you stainless whites",
            Price = 299.99m,
            QuantityInStock = 100,
            ProductCategoryId = 1,
            ImageUrl = "~/Images/Daily/Tide Detergent.png"
        },

        new Product
        {
            ProductId = 12,
            Name = "Pantene Pro-V Shampoo",
            Description = "Gives Benefit of Shampoo & Conditioner in one wash for Frizz Free & Silky Smooth Hair Give lasting strength for reduced hairfall due to breakage; Provide advanced nourishment and protection.",
            Price = 159.99m,
            QuantityInStock = 100,
            ProductCategoryId = 1,
            ImageUrl = "~/Images/Daily/Pantene ProV.png"
        },

        new Product
        {
            ProductId = 13,
            Name = "Colgate Maxfresh",
            Description = "Colgate Maxfresh toothpaste contains menthol that gives intense cooling and super freshness. It fights cavities, keeps germ build-up at bay and makes your teeth whiter on continuous use.",
            Price = 99.99m,
            QuantityInStock = 100,
            ProductCategoryId = 1,
            ImageUrl = "~/Images/Daily/Colgate Maxfresh.png"
        },

        new Product
        {
            ProductId = 14,
            Name = "Dawn Soap",
            Description = "Remove the grease on the utensil to provide excellent shine, Leaves utensils sparkling clean without any white residue, Gentle and safe on hands.",
            Price = 29.99m,
            QuantityInStock = 100,
            ProductCategoryId = 1,
            ImageUrl = "~/Images/Daily/Dawn Soap.png"
        },

        new Product
        {
            ProductId = 15,
            Name = "Toilet Paper",
            Description = "Soft two-ply toilet paper for gentle comfort. Strong and absorbent, each roll provides quality for everyday use. Individually wrapped for hygiene.",
            Price = 79.99m,
            QuantityInStock = 100,
            ProductCategoryId = 1,
            ImageUrl = "~/Images/Daily/Toilet Paper.png"
        },

        new Product
        {
            ProductId = 21,
            Name = "Tyson Fresh Chicken Breasts",
            Description = "Tyson chicken breasts, boneless and skinless, provide a convenient and protein-rich option for various meals. High-quality and easy to prepare, they are a versatile choice for delicious recipes.",
            Price = 249.99m,
            QuantityInStock = 100,
            ProductCategoryId = 2,
            ImageUrl = "~/Images/Groc/Tyson Breasts.png"
        },

         new Product
         {
             ProductId = 22,
             Name = "Bertolli Extra Virgin Olive oil",
             Description = "Bertolli Extra Virgin Olive Oil, a premium choice, is cold-pressed for a rich, fruity flavor. Perfect for enhancing culinary creations and salads with its authentic Italian taste.",
             Price = 189.99m,
             QuantityInStock = 100,
             ProductCategoryId = 2,
             ImageUrl = "~/Images/Groc/Bertolli Oliveoil.png"
         },
         new Product
         {
             ProductId = 23,
             Name = "Barilla Pasta",
             Description = "Barilla pasta, crafted from durum wheat semolina, delivers a perfect al dente texture. A versatile and reliable choice for creating delicious pasta dishes.",
             Price = 99.99m,
             QuantityInStock = 100,
             ProductCategoryId = 2,
             ImageUrl = "~/Images/Groc/Barilla Pasta.png"
         },
         new Product
         {
             ProductId = 24,
             Name = "Bush's Best Canned Beans",
             Description = "Bush's Best canned beans offer rich, hearty flavor and a convenient, ready-to-use option. Packed with quality ingredients, they make a versatile addition to various dishes.",
             Price = 39.99m,
             QuantityInStock = 100,
             ProductCategoryId = 2,
             ImageUrl = "~/Images/Groc/Bush Beans.png"
         },
         new Product
         {
             ProductId = 25,
             Name = "RedBull",
             Description = "Red Bull, a popular energy drink, provides a revitalizing boost with its caffeine and taurine-infused formula. Designed to enhance alertness and endurance for those needing an energy pick-me-up.",
             Price = 49.99m,
             QuantityInStock = 100,
             ProductCategoryId = 2,
             ImageUrl = "~/Images/Groc/Redbull.png"
         },
         new Product
         {
             ProductId = 31,
             Name = "Tiffany and Co. Heart Pendant Necklace",
             Description = "Aviators",
             Price = 5999.99m,
             QuantityInStock = 100,
             ProductCategoryId = 3,
             ImageUrl = "~/Images/Fas/Tiffany Heart.png"
         },

         new Product
         {
             ProductId = 32,
             Name = "Levis's 501 Original Fit Jeans",
             Description = "Classic Levi's Original Jeans feature a timeless straight-leg fit. Crafted from durable denim for lasting style and comfort. The iconic red tab adds a signature touch to this wardrobe essential.",
             Price = 2299.99m,
             QuantityInStock = 100,
             ProductCategoryId = 3,
             ImageUrl = "~/Images/Fas/Levi Jeans.png"
         },
         new Product
         {
             ProductId = 33,
             Name = "Dr.Marten's 1460 Ankle Boots ",
             Description = "Iconic Dr. Martens 1460 ankle boots featuring durable leather, iconic yellow stitching, and AirWair soles for comfort. A timeless and rebellious footwear staple with a distinctive edge.",
             Price = 3699.99m,
             QuantityInStock = 100,
             ProductCategoryId = 3,
             ImageUrl = "~/Images/Fas/Martens AnkleBoots.png"
         },
         new Product
         {
             ProductId = 34,
             Name = "Hermes Silk Scarf",
             Description = "Luxurious Hermes silk scarf, meticulously crafted with vibrant patterns and exquisite detail. Made from pure silk for a smooth and elegant feel against the skin. Elevate your attire with this timeless accessory that seamlessly combines artistry and sophistication.",
             Price = 4999.99m,
             QuantityInStock = 100,
             ProductCategoryId = 3,
             ImageUrl = "~/Images/Fas/Hermes Scarf.png"
         },
         new Product
         {
             ProductId = 35,
             Name = "Zara Faux Leather Jacket",
             Description = "Zara's faux leather jacket exudes edgy style with its sleek design. Crafted from high-quality faux leather for a cruelty-free fashion statement. Versatile and chic, perfect for elevating any casual or dressy look.",
             Price = 4599.99m,
             QuantityInStock = 100,
             ProductCategoryId = 3,
             ImageUrl = "~/Images/Fas/Zara Jacket.png"
         },
         new Product
         {
             ProductId = 41,
             Name = "Nike Air Zoom Pegasus 37 Running Shoes",
             Description = "Nike Air Zoom Pegasus 37 running shoes feature responsive cushioning and a breathable mesh upper for optimal comfort. Designed for runners seeking a lightweight yet supportive shoe for high-performance workouts.",
             Price = 9999.99m,
             QuantityInStock = 100,
             ProductCategoryId = 4,
             ImageUrl = "~/Images/Spor/Nike Airzooom.png"
         },

         new Product
         {
             ProductId = 42,
             Name = "Bowflex SelectTech 552 Dumbells",
             Description = "Bowflex SelectTech 552 Dumbbells combine multiple weights into one, easily adjustable set, ranging from 5 to 52.5 pounds. Compact and versatile, they offer efficient strength training with a simple dial system for quick weight changes.",
             Price = 4499.99m,
             QuantityInStock = 100,
             ProductCategoryId = 4,
             ImageUrl = "~/Images/Spor/Bowflex Dumbells.png"
         },
         new Product
         {
             ProductId = 43,
             Name = "Manduka Pro Yoga Mat",
             Description = "Manduka Pro Yoga Mat, known for its durability and high-density cushioning, provides a stable and comfortable practice surface. Crafted with closed-cell PVC material, it offers longevity and support for yoga enthusiasts.",
             Price = 699.99m,
             QuantityInStock = 100,
             ProductCategoryId = 4,
             ImageUrl = "~/Images/Spor/Manduka mat.png"
         },

          new Product
          {
              ProductId = 44,
              Name = "Wilson NFL Super Grip Football",
              Description = "Wilson NFL Super Grip Football, featuring a premium composite cover, provides excellent grip and durability. Ideal for recreational play and enhancing your football skills.",
              Price = 699.99m,
              QuantityInStock = 100,
              ProductCategoryId = 4,
              ImageUrl = "~/Images/Spor/NFL Footballl.png"
          },

           new Product
           {
               ProductId = 45,
               Name = "Hydro Flask Sports Water Bottle",
               Description = "Hydro Flask sports water bottle, renowned for its insulation technology, keeps beverages cold for up to 24 hours. Durable and BPA-free, it's a reliable companion for staying hydrated during workouts or outdoor activities.",
               Price = 799.99m,
               QuantityInStock = 100,
               ProductCategoryId = 4,
               ImageUrl = "~/Images/Spor/HydroFlask Bottle.png"
           }
           );

        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
    }

    public DbSet<ProductCategory> ProductCategories { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<Cart> Carts { get; set; }

    public DbSet<CartItem> CartItems { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderItem> OrderItems { get; set; }

    public DbSet<Wishlist> Wishlists { get; set; }

    public DbSet<WishlistItem> WishlistItems { get; set;}

    public DbSet<Location> Locations { get; set; }
}
