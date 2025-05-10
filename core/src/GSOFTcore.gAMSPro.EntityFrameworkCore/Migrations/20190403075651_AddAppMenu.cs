using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class AddAppMenu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TL_MENU",
                columns: table => new
                {
                    MENU_ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreationTime = table.Column<DateTime>(nullable: false, defaultValue: new DateTime(2019, 4, 3, 14, 56, 50, 905, DateTimeKind.Local).AddTicks(6023)),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true, defaultValue: new DateTime(2019, 4, 3, 14, 56, 50, 906, DateTimeKind.Local).AddTicks(5938)),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false, defaultValue: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    MENU_KEY = table.Column<string>(nullable: true),
                    MENU_PERMISSION = table.Column<string>(nullable: true),
                    MENU_ICON = table.Column<string>(nullable: true),
                    MENU_PARENT = table.Column<string>(nullable: true),
                    MENU_ROUTE = table.Column<string>(nullable: true),
                    MENU_ORDER = table.Column<int>(nullable: true),
                    AUTH_STATUS = table.Column<string>(nullable: true),
                    MAKER_ID = table.Column<string>(nullable: true),
                    CHECKER_ID = table.Column<string>(nullable: true),
                    DATE_APPROVED = table.Column<DateTime>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TL_MENU", x => x.MENU_ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TL_MENU");
        }
    }
}
