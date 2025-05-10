using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class AddBranch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "TL_MENU",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 193, DateTimeKind.Local).AddTicks(8332),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 3, 14, 56, 50, 906, DateTimeKind.Local).AddTicks(5938));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "TL_MENU",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 192, DateTimeKind.Local).AddTicks(9446),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 3, 14, 56, 50, 905, DateTimeKind.Local).AddTicks(6023));

            migrationBuilder.CreateTable(
                name: "CM_BRANCH",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    LastModificationTime = table.Column<DateTime>(nullable: true, defaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 194, DateTimeKind.Local).AddTicks(8465)),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    BRANCH_ID = table.Column<string>(maxLength: 15, nullable: true),
                    FATHER_ID = table.Column<string>(maxLength: 15, nullable: true),
                    IS_POTENTIAL = table.Column<string>(maxLength: 1, nullable: true),
                    BRANCH_CODE = table.Column<string>(maxLength: 10, nullable: true),
                    BRANCH_NAME = table.Column<string>(maxLength: 200, nullable: true),
                    DAO_CODE = table.Column<string>(maxLength: 40, nullable: true),
                    DAO_NAME = table.Column<string>(maxLength: 500, nullable: true),
                    REGION_ID = table.Column<string>(maxLength: 15, nullable: true),
                    BRANCH_TYPE = table.Column<string>(maxLength: 5, nullable: true),
                    ADDR = table.Column<string>(maxLength: 200, nullable: true),
                    PROVICE = table.Column<string>(maxLength: 500, nullable: true),
                    TEL = table.Column<string>(maxLength: 20, nullable: true),
                    TAX_NO = table.Column<string>(maxLength: 50, nullable: true),
                    NOTES = table.Column<string>(maxLength: 1000, nullable: true),
                    RECORD_STATUS = table.Column<string>(maxLength: 1, nullable: true),
                    MAKER_ID = table.Column<string>(maxLength: 15, nullable: true),
                    CREATE_DT = table.Column<DateTime>(nullable: true),
                    AUTH_STATUS = table.Column<string>(maxLength: 50, nullable: true),
                    CHECKER_ID = table.Column<string>(maxLength: 15, nullable: true),
                    APPROVE_DT = table.Column<DateTime>(nullable: true),
                    CreationTime = table.Column<DateTime>(nullable: false, defaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 194, DateTimeKind.Local).AddTicks(6735)),
                    CreatorUserId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CM_BRANCH", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CM_BRANCH");

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "TL_MENU",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 3, 14, 56, 50, 906, DateTimeKind.Local).AddTicks(5938),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 193, DateTimeKind.Local).AddTicks(8332));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "TL_MENU",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 3, 14, 56, 50, 905, DateTimeKind.Local).AddTicks(6023),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 192, DateTimeKind.Local).AddTicks(9446));
        }
    }
}
