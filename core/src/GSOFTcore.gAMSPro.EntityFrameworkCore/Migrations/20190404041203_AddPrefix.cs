using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class AddPrefix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "TL_MENU",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 758, DateTimeKind.Local).AddTicks(2924));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "TL_MENU",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 757, DateTimeKind.Local).AddTicks(3300));

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "CM_BRANCH",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local).AddTicks(3521));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "CM_BRANCH",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local).AddTicks(1684));

            migrationBuilder.CreateTable(
                name: "SYS_PREFIX",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 100, nullable: false),
                    Prefix = table.Column<string>(maxLength: 10, nullable: true),
                    Description = table.Column<string>(maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYS_PREFIX", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SYS_PREFIX");

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "TL_MENU",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 758, DateTimeKind.Local).AddTicks(2924),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "TL_MENU",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 757, DateTimeKind.Local).AddTicks(3300),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local));

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "CM_BRANCH",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local).AddTicks(3521),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "CM_BRANCH",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local).AddTicks(1684),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 4, 10, 59, 51, 759, DateTimeKind.Local));
        }
    }
}
