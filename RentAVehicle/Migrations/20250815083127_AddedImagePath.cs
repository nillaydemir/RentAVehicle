using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentAVehicle.Migrations
{
    /// <inheritdoc />
    public partial class AddedImagePath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CylinderCapacity",
                table: "Vehicles",
                newName: "EngineDisplacement");

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Vehicles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Vehicles");

            migrationBuilder.RenameColumn(
                name: "EngineDisplacement",
                table: "Vehicles",
                newName: "CylinderCapacity");
        }
    }
}
