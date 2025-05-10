using Microsoft.EntityFrameworkCore.Migrations;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class AddToolbar : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HAS_TOOLBAR",
                table: "TL_MENU",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HAS_TOOLBAR",
                table: "TL_MENU");
        }
    }
}
