using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class AddBranchId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CM_BRANCH",
                table: "CM_BRANCH");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "CM_BRANCH");

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "TL_MENU",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 457, DateTimeKind.Local).AddTicks(6074),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 193, DateTimeKind.Local).AddTicks(8332));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "TL_MENU",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 456, DateTimeKind.Local).AddTicks(6646),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 192, DateTimeKind.Local).AddTicks(9446));

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "CM_BRANCH",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 458, DateTimeKind.Local).AddTicks(6829),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 194, DateTimeKind.Local).AddTicks(8465));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "CM_BRANCH",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 458, DateTimeKind.Local).AddTicks(4960),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 194, DateTimeKind.Local).AddTicks(6735));

            migrationBuilder.AlterColumn<string>(
                name: "BRANCH_ID",
                table: "CM_BRANCH",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 15,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CM_BRANCH",
                table: "CM_BRANCH",
                column: "BRANCH_ID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CM_BRANCH",
                table: "CM_BRANCH");

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "TL_MENU",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 193, DateTimeKind.Local).AddTicks(8332),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 457, DateTimeKind.Local).AddTicks(6074));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "TL_MENU",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 192, DateTimeKind.Local).AddTicks(9446),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 456, DateTimeKind.Local).AddTicks(6646));

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModificationTime",
                table: "CM_BRANCH",
                nullable: true,
                defaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 194, DateTimeKind.Local).AddTicks(8465),
                oldClrType: typeof(DateTime),
                oldNullable: true,
                oldDefaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 458, DateTimeKind.Local).AddTicks(6829));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationTime",
                table: "CM_BRANCH",
                nullable: false,
                defaultValue: new DateTime(2019, 4, 3, 15, 55, 28, 194, DateTimeKind.Local).AddTicks(6735),
                oldClrType: typeof(DateTime),
                oldDefaultValue: new DateTime(2019, 4, 4, 9, 45, 40, 458, DateTimeKind.Local).AddTicks(4960));

            migrationBuilder.AlterColumn<string>(
                name: "BRANCH_ID",
                table: "CM_BRANCH",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 15);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "CM_BRANCH",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CM_BRANCH",
                table: "CM_BRANCH",
                column: "Id");
        }
    }
}
