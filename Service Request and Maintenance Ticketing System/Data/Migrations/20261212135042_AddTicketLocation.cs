using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Service_Request_and_Maintenance_Ticketing_System.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Tickets",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Location",
                table: "Tickets");
        }
    }
}
