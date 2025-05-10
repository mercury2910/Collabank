using Microsoft.EntityFrameworkCore.Migrations;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class RenameCmAllCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CM_ALLCODEs",
                table: "CM_ALLCODEs");

            migrationBuilder.RenameTable(
                name: "CM_ALLCODEs",
                newName: "CM_ALLCODE");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CM_ALLCODE",
                table: "CM_ALLCODE",
                column: "ID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CM_ALLCODE",
                table: "CM_ALLCODE");

            migrationBuilder.RenameTable(
                name: "CM_ALLCODE",
                newName: "CM_ALLCODEs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CM_ALLCODEs",
                table: "CM_ALLCODEs",
                column: "ID");
        }
    }
}
