using Microsoft.EntityFrameworkCore.Migrations;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class AddSysError : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SysErrors",
                columns: table => new
                {
                    ErrorCode = table.Column<string>(maxLength: 20, nullable: false),
                    ErrorDesc = table.Column<string>(maxLength: 1000, nullable: true),
                    Form = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SysErrors", x => x.ErrorCode);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SysErrors");
        }
    }
}
