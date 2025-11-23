using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopKartCapstoneMVC.Migrations
{
    public partial class locationseedtest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "LocationName", "Address", "PhoneNumber" },
                values: new object[] { "Chennai", "ShollingaNallur", "12345678910" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationName",
                keyValue: "Chennai");
        }
    }
}
