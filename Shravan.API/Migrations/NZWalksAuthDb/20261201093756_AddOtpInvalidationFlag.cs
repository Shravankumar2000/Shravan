using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shravan.API.Migrations.NZWalksAuthDb
{
    /// <inheritdoc />
    public partial class AddOtpInvalidationFlag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsInvalidated",
                table: "UserOtps",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsInvalidated",
                table: "UserOtps");
        }
    }
}
