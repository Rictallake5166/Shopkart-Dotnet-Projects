using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopKartCapstoneMVC.Migrations
{
    public partial class img2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 44,
                column: "ImageUrl",
                value: "~/Images/Spor/NFL Footballl.png");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 44,
                column: "ImageUrl",
                value: "~/Images/Spor/NFL Football.png");
        }
    }
}
