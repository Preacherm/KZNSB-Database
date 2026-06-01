using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DisabilityServices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPersonFields_Title_Race_Qualification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("06ebc95e-e2e0-4754-9264-09313fdce65a"));

            migrationBuilder.AddColumn<int>(
                name: "HighestQualification",
                table: "Persons",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Race",
                table: "Persons",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Persons",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PermissionType",
                table: "DataPermissions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Conditions",
                table: "DataPermissions",
                type: "nvarchar(max)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FirstName", "IsActive", "LastLogin", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("d28491e6-d167-4db6-8187-80e20b14b76b"), 0, "465d67b4-9e3e-4493-9901-147e4c3660a4", new DateTime(2025, 10, 29, 14, 7, 49, 671, DateTimeKind.Utc).AddTicks(4283), "admin@example.com", true, "", true, null, "", false, null, "ADMIN@EXAMPLE.COM", "ADMIN@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEGc55vx4lpScIKCUwH/QO5H1YAOy/LVGksDAtVL+M+nuq6GYpw1Ru3zbdpRmaGBPig==", null, false, 0, "632efc98-ee94-4960-91e8-67ed0f5dd047", false, "admin@example.com" });

            migrationBuilder.CreateIndex(
                name: "IX_DataPermissions_EntityId_EntityType",
                table: "DataPermissions",
                columns: new[] { "EntityId", "EntityType" });

            migrationBuilder.CreateIndex(
                name: "IX_DataPermissions_ExpiryDate",
                table: "DataPermissions",
                column: "ExpiryDate");

            migrationBuilder.CreateIndex(
                name: "IX_DataPermissions_IsActive",
                table: "DataPermissions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_DataPermissions_UserId_EntityType_EntityId_Permission_PermissionType",
                table: "DataPermissions",
                columns: new[] { "UserId", "EntityType", "EntityId", "Permission", "PermissionType" },
                unique: true,
                filter: "[IsActive] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DataPermissions_EntityId_EntityType",
                table: "DataPermissions");

            migrationBuilder.DropIndex(
                name: "IX_DataPermissions_ExpiryDate",
                table: "DataPermissions");

            migrationBuilder.DropIndex(
                name: "IX_DataPermissions_IsActive",
                table: "DataPermissions");

            migrationBuilder.DropIndex(
                name: "IX_DataPermissions_UserId_EntityType_EntityId_Permission_PermissionType",
                table: "DataPermissions");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("d28491e6-d167-4db6-8187-80e20b14b76b"));

            migrationBuilder.DropColumn(
                name: "HighestQualification",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "Race",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Persons");

            migrationBuilder.AlterColumn<string>(
                name: "PermissionType",
                table: "DataPermissions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Conditions",
                table: "DataPermissions",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FirstName", "IsActive", "LastLogin", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("06ebc95e-e2e0-4754-9264-09313fdce65a"), 0, "9b0d7980-9fee-4752-b9ed-39c7b481de9a", new DateTime(2025, 10, 29, 9, 43, 3, 433, DateTimeKind.Utc).AddTicks(240), "admin@example.com", true, "", true, null, "", false, null, "ADMIN@EXAMPLE.COM", "ADMIN@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEBEjK1DamaFQXtULrTJzu5Oe/hXt7P8Qgm+9DFTLbgaEDTrytitDEERoWx3Fe7iexQ==", null, false, 0, "5f97a56f-29a7-43fc-92ae-49df95506be6", false, "admin@example.com" });
        }
    }
}
