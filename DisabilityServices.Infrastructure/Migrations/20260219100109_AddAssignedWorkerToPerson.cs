using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DisabilityServices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignedWorkerToPerson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("d28491e6-d167-4db6-8187-80e20b14b76b"));

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedWorkerId",
                table: "Persons",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FirstName", "IsActive", "LastLogin", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("4ab9e959-e750-46b6-98bf-ae42650faa4f"), 0, "39c33f52-1692-4393-a77c-72e203c4f70f", new DateTime(2026, 2, 19, 10, 1, 5, 511, DateTimeKind.Utc).AddTicks(3387), "admin@example.com", true, "", true, null, "", false, null, "ADMIN@EXAMPLE.COM", "ADMIN@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEFKzuysb/kczsFMGKShNO2E0R6acnFvE277HHbcGtLdiCWumXkMYX9tn1FTgmwz95w==", null, false, 0, "a6c152ca-e871-45b5-940a-da3931c54077", false, "admin@example.com" });

            migrationBuilder.CreateIndex(
                name: "IX_Persons_AssignedWorkerId",
                table: "Persons",
                column: "AssignedWorkerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Persons_AspNetUsers_AssignedWorkerId",
                table: "Persons",
                column: "AssignedWorkerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Persons_AspNetUsers_AssignedWorkerId",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_Persons_AssignedWorkerId",
                table: "Persons");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("4ab9e959-e750-46b6-98bf-ae42650faa4f"));

            migrationBuilder.DropColumn(
                name: "AssignedWorkerId",
                table: "Persons");

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FirstName", "IsActive", "LastLogin", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("d28491e6-d167-4db6-8187-80e20b14b76b"), 0, "465d67b4-9e3e-4493-9901-147e4c3660a4", new DateTime(2025, 10, 29, 14, 7, 49, 671, DateTimeKind.Utc).AddTicks(4283), "admin@example.com", true, "", true, null, "", false, null, "ADMIN@EXAMPLE.COM", "ADMIN@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEGc55vx4lpScIKCUwH/QO5H1YAOy/LVGksDAtVL+M+nuq6GYpw1Ru3zbdpRmaGBPig==", null, false, 0, "632efc98-ee94-4960-91e8-67ed0f5dd047", false, "admin@example.com" });
        }
    }
}
