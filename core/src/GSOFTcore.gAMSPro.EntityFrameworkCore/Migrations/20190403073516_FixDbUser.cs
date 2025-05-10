using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class FixDbUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AbpPermissions_AbpUsers_UserId",
                table: "AbpPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpRoles_AbpUsers_CreatorUserId",
                table: "AbpRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpRoles_AbpUsers_DeleterUserId",
                table: "AbpRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpRoles_AbpUsers_LastModifierUserId",
                table: "AbpRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpSettings_AbpUsers_UserId",
                table: "AbpSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpTenants_AbpUsers_CreatorUserId",
                table: "AbpTenants");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpTenants_AbpUsers_DeleterUserId",
                table: "AbpTenants");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpTenants_AbpUsers_LastModifierUserId",
                table: "AbpTenants");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserClaims_AbpUsers_UserId",
                table: "AbpUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserLogins_AbpUsers_UserId",
                table: "AbpUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserOrganizationUnits_AbpUsers_UserId",
                table: "AbpUserOrganizationUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserRoles_AbpUsers_UserId",
                table: "AbpUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUsers_AbpUsers_CreatorUserId",
                table: "AbpUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUsers_AbpUsers_DeleterUserId",
                table: "AbpUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUsers_AbpUsers_LastModifierUserId",
                table: "AbpUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserTokens_AbpUsers_UserId",
                table: "AbpUserTokens");

            migrationBuilder.DropIndex(
                name: "IX_AbpUserOrganizationUnits_UserId",
                table: "AbpUserOrganizationUnits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpUsers",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "AbpUsers");

            migrationBuilder.RenameTable(
                name: "AbpUsers",
                newName: "TL_USER");

            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "TL_USER",
                newName: "TLNANME");

            migrationBuilder.RenameColumn(
                name: "LastModificationTime",
                table: "TL_USER",
                newName: "Birthday");

            migrationBuilder.RenameColumn(
                name: "DeletionTime",
                table: "TL_USER",
                newName: "APPROVE_DT");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUsers_TenantId_NormalizedUserName",
                table: "TL_USER",
                newName: "IX_TL_USER_TenantId_NormalizedUserName");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUsers_TenantId_NormalizedEmailAddress",
                table: "TL_USER",
                newName: "IX_TL_USER_TenantId_NormalizedEmailAddress");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUsers_LastModifierUserId",
                table: "TL_USER",
                newName: "IX_TL_USER_LastModifierUserId");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUsers_DeleterUserId",
                table: "TL_USER",
                newName: "IX_TL_USER_DeleterUserId");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUsers_CreatorUserId",
                table: "TL_USER",
                newName: "IX_TL_USER_CreatorUserId");

            migrationBuilder.AlterColumn<string>(
                name: "Surname",
                table: "TL_USER",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<bool>(
                name: "ShouldChangePasswordOnNextLogin",
                table: "TL_USER",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool));

            migrationBuilder.AlterColumn<string>(
                name: "NormalizedUserName",
                table: "TL_USER",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 256);

            migrationBuilder.AlterColumn<string>(
                name: "NormalizedEmailAddress",
                table: "TL_USER",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 256);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "TL_USER",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<bool>(
                name: "IsTwoFactorEnabled",
                table: "TL_USER",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool));

            migrationBuilder.AlterColumn<bool>(
                name: "IsPhoneNumberConfirmed",
                table: "TL_USER",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool));

            migrationBuilder.AlterColumn<bool>(
                name: "IsLockoutEnabled",
                table: "TL_USER",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool));

            migrationBuilder.AlterColumn<bool>(
                name: "IsEmailConfirmed",
                table: "TL_USER",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool));

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TL_USER",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool));

            migrationBuilder.AlterColumn<string>(
                name: "EmailAddress",
                table: "TL_USER",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 256);

            migrationBuilder.AlterColumn<int>(
                name: "AccessFailedCount",
                table: "TL_USER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<string>(
                name: "ADDRESS",
                table: "TL_USER",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AUTH_ID",
                table: "TL_USER",
                maxLength: 12,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AUTH_STATUS",
                table: "TL_USER",
                maxLength: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BRANCH_NAME",
                table: "TL_USER",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BRANCH_TYPE",
                table: "TL_USER",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EMAIL",
                table: "TL_USER",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TLFullName",
                table: "TL_USER",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ISAPPROVE",
                table: "TL_USER",
                maxLength: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ISFIRSTTIME",
                table: "TL_USER",
                maxLength: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MARKER_ID",
                table: "TL_USER",
                maxLength: 12,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PHONE",
                table: "TL_USER",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoleName",
                table: "TL_USER",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SECUR_CODE",
                table: "TL_USER",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SendActivationEmail",
                table: "TL_USER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TLSUBBRID",
                table: "TL_USER",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TLID",
                table: "TL_USER",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TL_USER",
                table: "TL_USER",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AbpPermissions_TL_USER_UserId",
                table: "AbpPermissions",
                column: "UserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpRoles_TL_USER_CreatorUserId",
                table: "AbpRoles",
                column: "CreatorUserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpRoles_TL_USER_DeleterUserId",
                table: "AbpRoles",
                column: "DeleterUserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpRoles_TL_USER_LastModifierUserId",
                table: "AbpRoles",
                column: "LastModifierUserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpSettings_TL_USER_UserId",
                table: "AbpSettings",
                column: "UserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpTenants_TL_USER_CreatorUserId",
                table: "AbpTenants",
                column: "CreatorUserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpTenants_TL_USER_DeleterUserId",
                table: "AbpTenants",
                column: "DeleterUserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpTenants_TL_USER_LastModifierUserId",
                table: "AbpTenants",
                column: "LastModifierUserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserClaims_TL_USER_UserId",
                table: "AbpUserClaims",
                column: "UserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserLogins_TL_USER_UserId",
                table: "AbpUserLogins",
                column: "UserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserRoles_TL_USER_UserId",
                table: "AbpUserRoles",
                column: "UserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserTokens_TL_USER_UserId",
                table: "AbpUserTokens",
                column: "UserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TL_USER_TL_USER_CreatorUserId",
                table: "TL_USER",
                column: "CreatorUserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TL_USER_TL_USER_DeleterUserId",
                table: "TL_USER",
                column: "DeleterUserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TL_USER_TL_USER_LastModifierUserId",
                table: "TL_USER",
                column: "LastModifierUserId",
                principalTable: "TL_USER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AbpPermissions_TL_USER_UserId",
                table: "AbpPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpRoles_TL_USER_CreatorUserId",
                table: "AbpRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpRoles_TL_USER_DeleterUserId",
                table: "AbpRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpRoles_TL_USER_LastModifierUserId",
                table: "AbpRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpSettings_TL_USER_UserId",
                table: "AbpSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpTenants_TL_USER_CreatorUserId",
                table: "AbpTenants");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpTenants_TL_USER_DeleterUserId",
                table: "AbpTenants");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpTenants_TL_USER_LastModifierUserId",
                table: "AbpTenants");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserClaims_TL_USER_UserId",
                table: "AbpUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserLogins_TL_USER_UserId",
                table: "AbpUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserRoles_TL_USER_UserId",
                table: "AbpUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserTokens_TL_USER_UserId",
                table: "AbpUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_TL_USER_TL_USER_CreatorUserId",
                table: "TL_USER");

            migrationBuilder.DropForeignKey(
                name: "FK_TL_USER_TL_USER_DeleterUserId",
                table: "TL_USER");

            migrationBuilder.DropForeignKey(
                name: "FK_TL_USER_TL_USER_LastModifierUserId",
                table: "TL_USER");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TL_USER",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "ADDRESS",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "AUTH_ID",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "AUTH_STATUS",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "BRANCH_NAME",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "BRANCH_TYPE",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "EMAIL",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "TLFullName",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "ISAPPROVE",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "ISFIRSTTIME",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "MARKER_ID",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "PHONE",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "RoleName",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "SECUR_CODE",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "SendActivationEmail",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "TLSUBBRID",
                table: "TL_USER");

            migrationBuilder.DropColumn(
                name: "TLID",
                table: "TL_USER");

            migrationBuilder.RenameTable(
                name: "TL_USER",
                newName: "AbpUsers");

            migrationBuilder.RenameColumn(
                name: "TLNANME",
                table: "AbpUsers",
                newName: "UserName");

            migrationBuilder.RenameColumn(
                name: "Birthday",
                table: "AbpUsers",
                newName: "LastModificationTime");

            migrationBuilder.RenameColumn(
                name: "APPROVE_DT",
                table: "AbpUsers",
                newName: "DeletionTime");

            migrationBuilder.RenameIndex(
                name: "IX_TL_USER_TenantId_NormalizedUserName",
                table: "AbpUsers",
                newName: "IX_AbpUsers_TenantId_NormalizedUserName");

            migrationBuilder.RenameIndex(
                name: "IX_TL_USER_TenantId_NormalizedEmailAddress",
                table: "AbpUsers",
                newName: "IX_AbpUsers_TenantId_NormalizedEmailAddress");

            migrationBuilder.RenameIndex(
                name: "IX_TL_USER_LastModifierUserId",
                table: "AbpUsers",
                newName: "IX_AbpUsers_LastModifierUserId");

            migrationBuilder.RenameIndex(
                name: "IX_TL_USER_DeleterUserId",
                table: "AbpUsers",
                newName: "IX_AbpUsers_DeleterUserId");

            migrationBuilder.RenameIndex(
                name: "IX_TL_USER_CreatorUserId",
                table: "AbpUsers",
                newName: "IX_AbpUsers_CreatorUserId");

            migrationBuilder.AlterColumn<string>(
                name: "Surname",
                table: "AbpUsers",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "ShouldChangePasswordOnNextLogin",
                table: "AbpUsers",
                nullable: false,
                oldClrType: typeof(bool),
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "NormalizedUserName",
                table: "AbpUsers",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NormalizedEmailAddress",
                table: "AbpUsers",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AbpUsers",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsTwoFactorEnabled",
                table: "AbpUsers",
                nullable: false,
                oldClrType: typeof(bool),
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "IsPhoneNumberConfirmed",
                table: "AbpUsers",
                nullable: false,
                oldClrType: typeof(bool),
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "IsLockoutEnabled",
                table: "AbpUsers",
                nullable: false,
                oldClrType: typeof(bool),
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "IsEmailConfirmed",
                table: "AbpUsers",
                nullable: false,
                oldClrType: typeof(bool),
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "AbpUsers",
                nullable: false,
                oldClrType: typeof(bool),
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "EmailAddress",
                table: "AbpUsers",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AccessFailedCount",
                table: "AbpUsers",
                nullable: false,
                oldClrType: typeof(int),
                oldDefaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "AbpUsers",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpUsers",
                table: "AbpUsers",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_AbpUserOrganizationUnits_UserId",
                table: "AbpUserOrganizationUnits",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AbpPermissions_AbpUsers_UserId",
                table: "AbpPermissions",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpRoles_AbpUsers_CreatorUserId",
                table: "AbpRoles",
                column: "CreatorUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpRoles_AbpUsers_DeleterUserId",
                table: "AbpRoles",
                column: "DeleterUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpRoles_AbpUsers_LastModifierUserId",
                table: "AbpRoles",
                column: "LastModifierUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpSettings_AbpUsers_UserId",
                table: "AbpSettings",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpTenants_AbpUsers_CreatorUserId",
                table: "AbpTenants",
                column: "CreatorUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpTenants_AbpUsers_DeleterUserId",
                table: "AbpTenants",
                column: "DeleterUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpTenants_AbpUsers_LastModifierUserId",
                table: "AbpTenants",
                column: "LastModifierUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserClaims_AbpUsers_UserId",
                table: "AbpUserClaims",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserLogins_AbpUsers_UserId",
                table: "AbpUserLogins",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserOrganizationUnits_AbpUsers_UserId",
                table: "AbpUserOrganizationUnits",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserRoles_AbpUsers_UserId",
                table: "AbpUserRoles",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUsers_AbpUsers_CreatorUserId",
                table: "AbpUsers",
                column: "CreatorUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUsers_AbpUsers_DeleterUserId",
                table: "AbpUsers",
                column: "DeleterUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUsers_AbpUsers_LastModifierUserId",
                table: "AbpUsers",
                column: "LastModifierUserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserTokens_AbpUsers_UserId",
                table: "AbpUserTokens",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
