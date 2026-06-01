using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DisabilityServices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SplitVisualDisabilityType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("e9aeac6f-3f22-4b22-89f4-da31eff7c975"));

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "DateOfBirth", "Email", "EmailConfirmed", "FirstName", "Gender", "IdNumber", "IsActive", "LastLogin", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("1e08e41a-10d0-4638-b07a-53cc00a6e881"), 0, "17e84de9-3d4c-4074-a27f-bb24482657eb", new DateTime(2026, 4, 9, 13, 39, 21, 566, DateTimeKind.Utc).AddTicks(8807), null, "admin@example.com", true, "", null, null, true, null, "", false, null, "ADMIN@EXAMPLE.COM", "ADMIN@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEDYElajRBtQRUjOX+TQDWeCHVqjqCT+XKYvX5+CfTXfACcEBPSW29Brw1EHkZMkBeQ==", null, false, 0, "30db3ac0-8b78-4d26-a8fc-fa9217837d0e", false, "admin@example.com" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("1e08e41a-10d0-4638-b07a-53cc00a6e881"));

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "DateOfBirth", "Email", "EmailConfirmed", "FirstName", "Gender", "IdNumber", "IsActive", "LastLogin", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("e9aeac6f-3f22-4b22-89f4-da31eff7c975"), 0, "a7d88008-beb8-443b-b2dc-4b3dc51d183e", new DateTime(2026, 4, 9, 11, 57, 15, 145, DateTimeKind.Utc).AddTicks(7916), null, "admin@example.com", true, "", null, null, true, null, "", false, null, "ADMIN@EXAMPLE.COM", "ADMIN@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEMEcKJtthLf7GEeemXxzNkegccEsrZEtZsMpxWwFZk5F3SNhrQ3Oug34cqHMVaAFNg==", null, false, 0, "28c04496-6ae7-4b7e-bca1-d4b72804c761", false, "admin@example.com" });
        }
    }
}
