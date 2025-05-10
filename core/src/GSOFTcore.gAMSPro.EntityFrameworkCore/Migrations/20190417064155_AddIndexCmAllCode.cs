using Microsoft.EntityFrameworkCore.Migrations;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class AddIndexCmAllCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "CDNAME",
                table: "CM_ALLCODE",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CM_ALLCODE_CDNAME",
                table: "CM_ALLCODE",
                column: "CDNAME");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CM_ALLCODE_CDNAME",
                table: "CM_ALLCODE");

            migrationBuilder.AlterColumn<string>(
                name: "CDNAME",
                table: "CM_ALLCODE",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
