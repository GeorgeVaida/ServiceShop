using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceShop.Migrations
{
    /// <inheritdoc />
    public partial class AddDeviceToTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeviceID",
                table: "Ticket",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Ticket_DeviceID",
                table: "Ticket",
                column: "DeviceID");

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_Device_DeviceID",
                table: "Ticket",
                column: "DeviceID",
                principalTable: "Device",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_Device_DeviceID",
                table: "Ticket");

            migrationBuilder.DropIndex(
                name: "IX_Ticket_DeviceID",
                table: "Ticket");

            migrationBuilder.DropColumn(
                name: "DeviceID",
                table: "Ticket");
        }
    }
}
