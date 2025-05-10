using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class AddCodeMaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "TL_MENU",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 758, DateTimeKind.Local).AddTicks(2924),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 457, DateTimeKind.Local).AddTicks(6074));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "TL_MENU",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 757, DateTimeKind.Local).AddTicks(3300),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 456, DateTimeKind.Local).AddTicks(6646));

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "CM_BRANCH",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local).AddTicks(3521),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 458, DateTimeKind.Local).AddTicks(6829));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "CM_BRANCH",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local).AddTicks(1684),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 458, DateTimeKind.Local).AddTicks(4960));

            migrationBuilder.CreateTable(
                name: "SYS_CODEMASTERS",
                columns: table => new
                {
                    Prefix = table.Column<string>(maxLength: 10, nullable: false),
                    CurValue = table.Column<decimal>(nullable: false),
                    Description = table.Column<string>(maxLength: 500, nullable: true),
                    Active = table.Column<string>(maxLength: 1, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYS_CODEMASTERS", x => x.Prefix);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SYS_CODEMASTERS");

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "TL_MENU",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 457, DateTimeKind.Local).AddTicks(6074),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 758, DateTimeKind.Local).AddTicks(2924));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "TL_MENU",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 456, DateTimeKind.Local).AddTicks(6646),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 757, DateTimeKind.Local).AddTicks(3300));

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "CM_BRANCH",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 458, DateTimeKind.Local).AddTicks(6829),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local).AddTicks(3521));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "CM_BRANCH",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 458, DateTimeKind.Local).AddTicks(4960),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local).AddTicks(1684));
        }
    }
}
