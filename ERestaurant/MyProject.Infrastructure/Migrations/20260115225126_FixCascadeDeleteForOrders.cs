using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyProject.Infrastructure.Migrations
{
   
    public partial class FixCascadeDeleteForOrders : Migration
    {
    
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__OrderItem__Order__6E01572D",
                table: "OrderItems");

            migrationBuilder.AddForeignKey(
                name: "FK__OrderItem__Order__6E01572D",
                table: "OrderItems",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.DropForeignKey(
                name: "FK__Reviews__OrderId__73BA3083",
                table: "Reviews");

            migrationBuilder.AddForeignKey(
                name: "FK__Reviews__OrderId__73BA3083",
                table: "Reviews",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__OrderItem__Order__6E01572D",
                table: "OrderItems");

            migrationBuilder.AddForeignKey(
                name: "FK__OrderItem__Order__6E01572D",
                table: "OrderItems",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropForeignKey(
                name: "FK__Reviews__OrderId__73BA3083",
                table: "Reviews");

            migrationBuilder.AddForeignKey(
                name: "FK__Reviews__OrderId__73BA3083",
                table: "Reviews",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

    }
}
