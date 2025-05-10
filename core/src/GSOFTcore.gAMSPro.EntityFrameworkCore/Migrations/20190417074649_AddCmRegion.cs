using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class AddCmRegion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CM_REGION",
                columns: table => new
                {
                    REGION_ID = table.Column<string>(maxLength: 15, nullable: false),
                    REGION_CODE = table.Column<string>(maxLength: 15, nullable: true),
                    REGION_NAME = table.Column<string>(maxLength: 200, nullable: true),
                    NOTES = table.Column<string>(maxLength: 1000, nullable: true),
                    RECORD_STATUS = table.Column<string>(maxLength: 1, nullable: true),
                    MAKER_ID = table.Column<string>(maxLength: 50, nullable: true),
                    CREATE_DT = table.Column<DateTime>(nullable: true),
                    AUTH_STATUS = table.Column<string>(maxLength: 50, nullable: true),
                    CHECKER_ID = table.Column<string>(maxLength: 12, nullable: true),
                    APPROVE_DT = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CM_REGION", x => x.REGION_ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CM_REGION");
        }
    }
}
