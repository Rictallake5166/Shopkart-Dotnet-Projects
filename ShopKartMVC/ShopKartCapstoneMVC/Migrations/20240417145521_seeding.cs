using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopKartCapstoneMVC.Migrations
{
    public partial class seeding : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ProductCategories",
                columns: new[] { "ProductCategoryId", "Name" },
                values: new object[,]
                {
                    { 1, "Daily Needs" },
                    { 2, "Grocery" },
                    { 3, "Fashion" },
                    { 4, "Sports" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Description", "ImageUrl", "Name", "Price", "ProductCategoryId", "QuantityInStock" },
                values: new object[,]
                {
                    { 11, "Tide Plus Double Power has STAIN MAGNETS which remove the toughest of stains to give you stainless whites", "~/Images/Daily/Tide Detergent.png", "Tide Detergent", 299.99m, 1, 100 },
                    { 12, "Gives Benefit of Shampoo & Conditioner in one wash for Frizz Free & Silky Smooth Hair Give lasting strength for reduced hairfall due to breakage; Provide advanced nourishment and protection.", "~/Images/Daily/Pantene ProV.png", "Pantene Pro-V Shampoo", 159.99m, 1, 100 },
                    { 13, "Colgate Maxfresh toothpaste contains menthol that gives intense cooling and super freshness. It fights cavities, keeps germ build-up at bay and makes your teeth whiter on continuous use.", "~/Images/Daily/Colgate Maxfresh.png", "Colgate Maxfresh", 99.99m, 1, 100 },
                    { 14, "Remove the grease on the utensil to provide excellent shine, Leaves utensils sparkling clean without any white residue, Gentle and safe on hands.", "~/Images/Daily/Dawn Soap.png", "Dawn Soap", 29.99m, 1, 100 },
                    { 15, "Soft two-ply toilet paper for gentle comfort. Strong and absorbent, each roll provides quality for everyday use. Individually wrapped for hygiene.", "~/Images/Daily/Toilet Paper.png", "Toilet Paper", 79.99m, 1, 100 },
                    { 21, "Tyson chicken breasts, boneless and skinless, provide a convenient and protein-rich option for various meals. High-quality and easy to prepare, they are a versatile choice for delicious recipes.", "~/Images/Groc/Tyson Breasts.png", "Tyson Fresh Chicken Breasts", 249.99m, 2, 100 },
                    { 22, "Bertolli Extra Virgin Olive Oil, a premium choice, is cold-pressed for a rich, fruity flavor. Perfect for enhancing culinary creations and salads with its authentic Italian taste.", "~/Images/Groc/Bertolli Oliveoil.png", "Bertolli Extra Virgin Olive oil", 189.99m, 2, 100 },
                    { 23, "Barilla pasta, crafted from durum wheat semolina, delivers a perfect al dente texture. A versatile and reliable choice for creating delicious pasta dishes.", "~/Images/Groc/Barilla Pasta.png", "Barilla Pasta", 99.99m, 2, 100 },
                    { 24, "Bush's Best canned beans offer rich, hearty flavor and a convenient, ready-to-use option. Packed with quality ingredients, they make a versatile addition to various dishes.", "~/Images/Groc/Bush Beans.png", "Bush's Best Canned Beans", 39.99m, 2, 100 },
                    { 25, "Red Bull, a popular energy drink, provides a revitalizing boost with its caffeine and taurine-infused formula. Designed to enhance alertness and endurance for those needing an energy pick-me-up.", "~/Images/Groc/Redbull.png", "RedBull", 49.99m, 2, 100 },
                    { 31, "Aviators", "~/Images/Fas/Tiffany Heart.png", "Tiffany and Co. Heart Pendant Necklace", 5999.99m, 3, 100 },
                    { 32, "Classic Levi's Original Jeans feature a timeless straight-leg fit. Crafted from durable denim for lasting style and comfort. The iconic red tab adds a signature touch to this wardrobe essential.", "~/Images/Fas/Levi Jeans.png", "Levis's 501 Original Fit Jeans", 2299.99m, 3, 100 },
                    { 33, "Iconic Dr. Martens 1460 ankle boots featuring durable leather, iconic yellow stitching, and AirWair soles for comfort. A timeless and rebellious footwear staple with a distinctive edge.", "~/Images/Fas/Martens AnkleBoots.png", "Dr.Marten's 1460 Ankle Boots ", 3699.99m, 3, 100 },
                    { 34, "Luxurious Hermes silk scarf, meticulously crafted with vibrant patterns and exquisite detail. Made from pure silk for a smooth and elegant feel against the skin. Elevate your attire with this timeless accessory that seamlessly combines artistry and sophistication.", "~/Images/Fas/Hermes Scarf.png", "Hermes Silk Scarf", 4999.99m, 3, 100 },
                    { 35, "Zara's faux leather jacket exudes edgy style with its sleek design. Crafted from high-quality faux leather for a cruelty-free fashion statement. Versatile and chic, perfect for elevating any casual or dressy look.", "~/Images/Fas/Zara Jacket.png", "Zara Faux Leather Jacket", 4599.99m, 3, 100 },
                    { 41, "Nike Air Zoom Pegasus 37 running shoes feature responsive cushioning and a breathable mesh upper for optimal comfort. Designed for runners seeking a lightweight yet supportive shoe for high-performance workouts.", "~/Images/Spor/Nike Airzoom.png", "Nike Air Zoom Pegasus 37 Running Shoes", 9999.99m, 4, 100 },
                    { 42, "Bowflex SelectTech 552 Dumbbells combine multiple weights into one, easily adjustable set, ranging from 5 to 52.5 pounds. Compact and versatile, they offer efficient strength training with a simple dial system for quick weight changes.", "~/Images/Spor/Bowflex Dumbells.png", "Bowflex SelectTech 552 Dumbells", 4499.99m, 4, 100 },
                    { 43, "Manduka Pro Yoga Mat, known for its durability and high-density cushioning, provides a stable and comfortable practice surface. Crafted with closed-cell PVC material, it offers longevity and support for yoga enthusiasts.", "~/Images/Spor/Manduka mat.png", "Manduka Pro Yoga Mat", 699.99m, 4, 100 },
                    { 44, "Wilson NFL Super Grip Football, featuring a premium composite cover, provides excellent grip and durability. Ideal for recreational play and enhancing your football skills.", "~/Images/Spor/NFL Football.png", "Wilson NFL Super Grip Football", 699.99m, 4, 100 },
                    { 45, "Hydro Flask sports water bottle, renowned for its insulation technology, keeps beverages cold for up to 24 hours. Durable and BPA-free, it's a reliable companion for staying hydrated during workouts or outdoor activities.", "~/Images/Spor/HydroFlask Bottle.png", "Hydro Flask Sports Water Bottle", 799.99m, 4, 100 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "ProductCategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "ProductCategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "ProductCategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "ProductCategoryId",
                keyValue: 4);
        }
    }
}
