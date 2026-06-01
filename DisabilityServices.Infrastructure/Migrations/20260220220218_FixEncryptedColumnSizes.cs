using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DisabilityServices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixEncryptedColumnSizes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DisabilityProfiles_Persons_PersonId",
                table: "DisabilityProfiles");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("4ab9e959-e750-46b6-98bf-ae42650faa4f"));

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Persons",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdentityNumber",
                table: "Persons",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Persons",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FirstName", "IsActive", "LastLogin", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("bc85459c-dc86-4ddd-8e54-19feaf0656bc"), 0, "47ddd135-229e-494d-a8ba-291ac8751bcd", new DateTime(2026, 2, 20, 22, 2, 15, 270, DateTimeKind.Utc).AddTicks(4001), "admin@example.com", true, "", true, null, "", false, null, "ADMIN@EXAMPLE.COM", "ADMIN@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEDjtkUrSfssE1bitygOgVx+LaJ3w335FX4MvJb3jtjTHu9R3lIAem0i3c0DyktldkQ==", null, false, 0, "522bf9e8-ac62-4602-9a3c-20d0f8228e00", false, "admin@example.com" });

            migrationBuilder.AddForeignKey(
                name: "FK_DisabilityProfiles_Persons_PersonId",
                table: "DisabilityProfiles",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DisabilityProfiles_Persons_PersonId",
                table: "DisabilityProfiles");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("bc85459c-dc86-4ddd-8e54-19feaf0656bc"));

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Persons",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdentityNumber",
                table: "Persons",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Persons",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FirstName", "IsActive", "LastLogin", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("4ab9e959-e750-46b6-98bf-ae42650faa4f"), 0, "39c33f52-1692-4393-a77c-72e203c4f70f", new DateTime(2026, 2, 19, 10, 1, 5, 511, DateTimeKind.Utc).AddTicks(3387), "admin@example.com", true, "", true, null, "", false, null, "ADMIN@EXAMPLE.COM", "ADMIN@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEFKzuysb/kczsFMGKShNO2E0R6acnFvE277HHbcGtLdiCWumXkMYX9tn1FTgmwz95w==", null, false, 0, "a6c152ca-e871-45b5-940a-da3931c54077", false, "admin@example.com" });

            migrationBuilder.AddForeignKey(
                name: "FK_DisabilityProfiles_Persons_PersonId",
                table: "DisabilityProfiles",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
