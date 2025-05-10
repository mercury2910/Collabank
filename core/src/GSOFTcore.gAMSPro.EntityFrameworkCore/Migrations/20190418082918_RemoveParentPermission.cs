using Microsoft.EntityFrameworkCore.Migrations;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class RemoveParentPermission : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MENU_PARENT_PERMISSION",
                table: "TL_MENU");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MENU_PARENT_PERMISSION",
                table: "TL_MENU",
                nullable: true);
        }
    }
}
