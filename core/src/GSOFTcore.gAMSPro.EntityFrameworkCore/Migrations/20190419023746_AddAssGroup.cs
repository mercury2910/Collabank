using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class AddAssGroup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ASS_GROUP",
                columns: table => new
                {
                    GROUP_ID = table.Column<string>(maxLength: 15, nullable: false),
                    TYPE_ID = table.Column<string>(maxLength: 15, nullable: true),
                    GROUP_CODE = table.Column<string>(maxLength: 100, nullable: true),
                    GROUP_NAME = table.Column<string>(maxLength: 200, nullable: true),
                    PARENT_ID = table.Column<string>(maxLength: 15, nullable: true),
                    IS_LEAF = table.Column<string>(maxLength: 1, nullable: true),
                    GROUP_LEVEL = table.Column<int>(nullable: true),
                    ASS_CAT = table.Column<string>(maxLength: 10, nullable: true),
                    AMORT_ACCTNO = table.Column<string>(maxLength: 50, nullable: true),
                    EXP_ACCTNO = table.Column<string>(maxLength: 50, nullable: true),
                    INC_ACCTNO = table.Column<string>(maxLength: 50, nullable: true),
                    LIQ_ACCTNO = table.Column<string>(maxLength: 50, nullable: true),
                    ASSET_ACCTNO = table.Column<string>(maxLength: 50, nullable: true),
                    ASSET_ACCTNO_NHNN = table.Column<string>(maxLength: 50, nullable: true),
                    AMORT_MONTH = table.Column<int>(nullable: true),
                    AMORT_RATE = table.Column<decimal>(nullable: true),
                    NOTES = table.Column<string>(maxLength: 1000, nullable: true),
                    RECORD_STATUS = table.Column<string>(maxLength: 1, nullable: true),
                    AUTH_STATUS = table.Column<string>(maxLength: 1, nullable: true),
                    MAKER_ID = table.Column<string>(maxLength: 15, nullable: true),
                    CREATE_DT = table.Column<DateTime>(nullable: true),
                    CHECKER_ID = table.Column<string>(maxLength: 15, nullable: true),
                    APPROVE_DT = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ASS_GROUP", x => x.GROUP_ID);
                });

            migrationBuilder.CreateTable(
                name: "CM_AUTH_STATUS",
                columns: table => new
                {
                    AUTH_STATUS = table.Column<string>(maxLength: 1, nullable: false),
                    AUTH_STATUS_NAME = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CM_AUTH_STATUS", x => x.AUTH_STATUS);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ASS_GROUP");

            migrationBuilder.DropTable(
                name: "CM_AUTH_STATUS");
        }
    }
}
