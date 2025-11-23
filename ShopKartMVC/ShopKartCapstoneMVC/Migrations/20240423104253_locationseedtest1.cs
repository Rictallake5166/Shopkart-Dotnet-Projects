using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopKartCapstoneMVC.Migrations
{
    public partial class locationseedtest1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationName",
                keyValue: "Chennai",
                columns: new[] { "Address", "PhoneNumber" },
                values: new object[] { "12A, Anna Salai", "044-12345678" });

            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "LocationName", "Address", "PhoneNumber" },
                values: new object[,]
                {
                    { "Ahmedabad", "25, Ashram Road", "079-55557777" },
                    { "Bangalore", "30, MG Road", "080-23456789" },
                    { "Delhi", "15, Connaught Place", "011-55556666" },
                    { "Hyderabad", "10, Banjara Hills", "040-11112222" },
                    { "Jaipur", "18, MI Road", "0141-88889999" },
                    { "Kolkata", "8, Park Street", "033-78901234" },
                    { "Lucknow", "7, Hazratganj", "0522-99990000" },
                    { "Mumbai", "20, Bandra Kurla Complex", "022-98765432" },
                    { "Pune", "5, Koregaon Park", "020-33334444" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationName",
                keyValue: "Ahmedabad");

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationName",
                keyValue: "Bangalore");

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationName",
                keyValue: "Delhi");

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationName",
                keyValue: "Hyderabad");

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationName",
                keyValue: "Jaipur");

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationName",
                keyValue: "Kolkata");

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationName",
                keyValue: "Lucknow");

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationName",
                keyValue: "Mumbai");

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "LocationName",
                keyValue: "Pune");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationName",
                keyValue: "Chennai",
                columns: new[] { "Address", "PhoneNumber" },
                values: new object[] { "ShollingaNallur", "12345678910" });
        }
    }
}
