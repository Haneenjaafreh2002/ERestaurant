using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyProject.Infrastructure.Migrations
{

    public partial class AddDeliveryLocation : Migration
    {
        
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddressBuilding",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "AddressCity",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "AddressStreet",
                table: "Orders",
                newName: "DeliveryLocation");
        }

       
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DeliveryLocation",
                table: "Orders",
                newName: "AddressStreet");

            migrationBuilder.AddColumn<string>(
                name: "AddressBuilding",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AddressCity",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
