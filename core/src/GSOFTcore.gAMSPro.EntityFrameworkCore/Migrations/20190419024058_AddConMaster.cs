using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class AddConMaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CON_MASTER",
                columns: table => new
                {
                    CONSTRUCT_ID = table.Column<string>(maxLength: 15, nullable: false),
                    CONSTRUCT_CODE = table.Column<string>(maxLength: 15, nullable: true),
                    CONSTRUCT_NAME = table.Column<string>(maxLength: 100, nullable: true),
                    PLAN_ID = table.Column<string>(maxLength: 15, nullable: true),
                    DIVI_ID = table.Column<string>(maxLength: 15, nullable: true),
                    CONSTRUCT_ADDR = table.Column<string>(maxLength: 200, nullable: true),
                    LENGTH = table.Column<decimal>(nullable: true),
                    WIDTH = table.Column<decimal>(nullable: true),
                    CONSTRUCT_AREA = table.Column<decimal>(nullable: true),
                    FLOORS = table.Column<int>(nullable: true),
                    FLOORS_AREA = table.Column<decimal>(nullable: true),
                    YEAR_EXE = table.Column<string>(maxLength: 4, nullable: true),
                    CONSTRUCT_TYPE = table.Column<string>(maxLength: 4, nullable: true),
                    TOTAL_AMT = table.Column<decimal>(nullable: true),
                    COST_ESTIMATE = table.Column<decimal>(nullable: true),
                    COST_EXE = table.Column<decimal>(nullable: true),
                    COST_INCURRED = table.Column<decimal>(nullable: true),
                    CONST_PURPOSE = table.Column<string>(maxLength: 15, nullable: true),
                    DESCRIPTION = table.Column<string>(maxLength: 2000, nullable: true),
                    START_DT = table.Column<DateTime>(nullable: true),
                    END_DT = table.Column<DateTime>(nullable: true),
                    DATE_EXE = table.Column<DateTime>(nullable: true),
                    COMPLETION_DT = table.Column<DateTime>(nullable: true),
                    IS_FINISH = table.Column<string>(maxLength: 1, nullable: true),
                    CONSTRUCT_PROGRESS = table.Column<decimal>(nullable: true),
                    RECORD_STATUS = table.Column<string>(maxLength: 1, nullable: true),
                    MAKER_ID = table.Column<string>(maxLength: 15, nullable: true),
                    CREATE_DT = table.Column<DateTime>(nullable: true),
                    AUTH_STATUS = table.Column<string>(maxLength: 1, nullable: true),
                    CHECKER_ID = table.Column<string>(maxLength: 15, nullable: true),
                    APPROVE_DT = table.Column<DateTime>(nullable: true),
                    CONST_ID = table.Column<string>(maxLength: 15, nullable: true),
                    REQUEST_ID = table.Column<string>(maxLength: 15, nullable: true),
                    BRANCH_ID = table.Column<string>(maxLength: 15, nullable: true),
                    STREET = table.Column<string>(maxLength: 200, nullable: true),
                    LOCATION = table.Column<string>(maxLength: 15, nullable: true),
                    SCALE = table.Column<string>(maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CON_MASTER", x => x.CONSTRUCT_ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CON_MASTER");
        }
    }
}
