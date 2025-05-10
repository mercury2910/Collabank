using Microsoft.EntityFrameworkCore.Migrations;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class RenameSysError : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SysErrors",
                table: "SysErrors");

            migrationBuilder.RenameTable(
                name: "SysErrors",
                newName: "SYS_ERROR");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SYS_ERROR",
                table: "SYS_ERROR",
                column: "ErrorCode");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SYS_ERROR",
                table: "SYS_ERROR");

            migrationBuilder.RenameTable(
                name: "SYS_ERROR",
                newName: "SysErrors");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SysErrors",
                table: "SysErrors",
                column: "ErrorCode");
        }
    }
}
