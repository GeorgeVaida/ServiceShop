using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceShop.Migrations
{
    /// <inheritdoc />
    public partial class MemberCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Device_Category_CategoryId",
                table: "Device");

            migrationBuilder.DropForeignKey(
                name: "FK_Device_Customer_CustomerId",
                table: "Device");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "Device",
                newName: "CustomerID");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "Device",
                newName: "CategoryID");

            migrationBuilder.RenameIndex(
                name: "IX_Device_CustomerId",
                table: "Device",
                newName: "IX_Device_CustomerID");

            migrationBuilder.RenameIndex(
                name: "IX_Device_CategoryId",
                table: "Device",
                newName: "IX_Device_CategoryID");

            migrationBuilder.AddForeignKey(
                name: "FK_Device_Category_CategoryID",
                table: "Device",
                column: "CategoryID",
                principalTable: "Category",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Device_Customer_CustomerID",
                table: "Device",
                column: "CustomerID",
                principalTable: "Customer",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Device_Category_CategoryID",
                table: "Device");

            migrationBuilder.DropForeignKey(
                name: "FK_Device_Customer_CustomerID",
                table: "Device");

            migrationBuilder.RenameColumn(
                name: "CustomerID",
                table: "Device",
                newName: "CustomerId");

            migrationBuilder.RenameColumn(
                name: "CategoryID",
                table: "Device",
                newName: "CategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Device_CustomerID",
                table: "Device",
                newName: "IX_Device_CustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_Device_CategoryID",
                table: "Device",
                newName: "IX_Device_CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Device_Category_CategoryId",
                table: "Device",
                column: "CategoryId",
                principalTable: "Category",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Device_Customer_CustomerId",
                table: "Device",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
