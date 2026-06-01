using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DisabilityServices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceTypeEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Services_IsActive_ServiceType",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_ServiceType",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_ServiceCategories_Name",
                table: "ServiceCategories");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("bc85459c-dc86-4ddd-8e54-19feaf0656bc"));

            migrationBuilder.DropColumn(
                name: "ServiceType",
                table: "Services");

            migrationBuilder.AddColumn<Guid>(
                name: "ServiceTypeId",
                table: "Services",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ServiceTypeId",
                table: "ServiceCategories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ServiceTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceTypes_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceTypes_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FirstName", "IsActive", "LastLogin", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("e0c543d9-aa56-4b6f-bd65-3652f409e2d6"), 0, "cacc6f82-a7d0-4b31-bff7-624f9657522b", new DateTime(2026, 3, 5, 13, 51, 30, 221, DateTimeKind.Utc).AddTicks(8845), "admin@example.com", true, "", true, null, "", false, null, "ADMIN@EXAMPLE.COM", "ADMIN@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEPu5KXL2aGYP2CvFDiZKR232jWSUpwP5tqxPaD4sSAGPhSf3Y7Fc0WDBJxhtz1PReg==", null, false, 0, "8878e4ce-8b8e-42fb-b98e-f236815f2ec0", false, "admin@example.com" });

            migrationBuilder.CreateIndex(
                name: "IX_Services_IsActive_ServiceTypeId",
                table: "Services",
                columns: new[] { "IsActive", "ServiceTypeId" });

            migrationBuilder.CreateIndex(
                name: "IX_Services_ServiceTypeId",
                table: "Services",
                column: "ServiceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCategories_Name_ServiceTypeId",
                table: "ServiceCategories",
                columns: new[] { "Name", "ServiceTypeId" },
                unique: true,
                filter: "[ServiceTypeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCategories_ServiceTypeId",
                table: "ServiceCategories",
                column: "ServiceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTypes_CreatedById",
                table: "ServiceTypes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTypes_DisplayOrder",
                table: "ServiceTypes",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTypes_IsActive",
                table: "ServiceTypes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTypes_Name",
                table: "ServiceTypes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTypes_UpdatedById",
                table: "ServiceTypes",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceCategories_ServiceTypes_ServiceTypeId",
                table: "ServiceCategories",
                column: "ServiceTypeId",
                principalTable: "ServiceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_ServiceTypes_ServiceTypeId",
                table: "Services",
                column: "ServiceTypeId",
                principalTable: "ServiceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Seed Service Types
            migrationBuilder.Sql(@"
                DECLARE @now DATETIME2 = GETUTCDATE();

                -- Training & Skills Development
                DECLARE @trainingId UNIQUEIDENTIFIER = NEWID();
                INSERT INTO ServiceTypes (Id, Name, Description, Icon, Color, DisplayOrder, CreatedAt, UpdatedAt, IsActive, IsDeleted)
                VALUES (@trainingId, 'Training & Skills Development', 'Programs focused on developing practical skills and competencies', 'school', '#3B82F6', 1, @now, @now, 1, 0);

                -- Social Development
                DECLARE @socialId UNIQUEIDENTIFIER = NEWID();
                INSERT INTO ServiceTypes (Id, Name, Description, Icon, Color, DisplayOrder, CreatedAt, UpdatedAt, IsActive, IsDeleted)
                VALUES (@socialId, 'Social Development', 'Support services for social welfare and community integration', 'people', '#EC4899', 2, @now, @now, 1, 0);

                -- Health
                DECLARE @healthId UNIQUEIDENTIFIER = NEWID();
                INSERT INTO ServiceTypes (Id, Name, Description, Icon, Color, DisplayOrder, CreatedAt, UpdatedAt, IsActive, IsDeleted)
                VALUES (@healthId, 'Health', 'Healthcare and medical support services', 'heart-pulse', '#EF4444', 3, @now, @now, 1, 0);

                -- Residential Facility
                DECLARE @residentialId UNIQUEIDENTIFIER = NEWID();
                INSERT INTO ServiceTypes (Id, Name, Description, Icon, Color, DisplayOrder, CreatedAt, UpdatedAt, IsActive, IsDeleted)
                VALUES (@residentialId, 'Residential Facility', 'Accommodation and residential care services', 'house', '#F97316', 4, @now, @now, 1, 0);

                -- Education
                DECLARE @educationId UNIQUEIDENTIFIER = NEWID();
                INSERT INTO ServiceTypes (Id, Name, Description, Icon, Color, DisplayOrder, CreatedAt, UpdatedAt, IsActive, IsDeleted)
                VALUES (@educationId, 'Education', 'Educational programs and academic support services', 'book', '#8B5CF6', 5, @now, @now, 1, 0);

                -- Employment
                DECLARE @employmentId UNIQUEIDENTIFIER = NEWID();
                INSERT INTO ServiceTypes (Id, Name, Description, Icon, Color, DisplayOrder, CreatedAt, UpdatedAt, IsActive, IsDeleted)
                VALUES (@employmentId, 'Employment', 'Job placement and employment readiness services', 'briefcase', '#22C55E', 6, @now, @now, 1, 0);

                -- Seed Categories for Training & Skills Development
                INSERT INTO ServiceCategories (Id, Name, Description, ServiceTypeId, CreatedAt, UpdatedAt, IsActive, IsDeleted)
                VALUES
                    (NEWID(), 'Computer Literacy', 'Basic and advanced computer skills training', @trainingId, @now, @now, 1, 0),
                    (NEWID(), 'Furniture Production', 'Woodworking and furniture manufacturing skills', @trainingId, @now, @now, 1, 0),
                    (NEWID(), 'Cane Weaving', 'Traditional cane weaving and craft skills', @trainingId, @now, @now, 1, 0),
                    (NEWID(), 'Orientation & Mobility Training', 'Navigation and independent movement training', @trainingId, @now, @now, 1, 0),
                    (NEWID(), 'Braille Literacy', 'Reading and writing in Braille', @trainingId, @now, @now, 1, 0);

                -- Seed Categories for Social Development
                INSERT INTO ServiceCategories (Id, Name, Description, ServiceTypeId, CreatedAt, UpdatedAt, IsActive, IsDeleted)
                VALUES
                    (NEWID(), 'Counselling', 'Professional counselling and psychological support', @socialId, @now, @now, 1, 0),
                    (NEWID(), 'Family Support', 'Support services for families of persons with disabilities', @socialId, @now, @now, 1, 0),
                    (NEWID(), 'Social Security Grant', 'Assistance with disability and social security grants', @socialId, @now, @now, 1, 0);

                -- Seed Categories for Health
                INSERT INTO ServiceCategories (Id, Name, Description, ServiceTypeId, CreatedAt, UpdatedAt, IsActive, IsDeleted)
                VALUES
                    (NEWID(), 'Screening & Eye Test', 'Vision screening and eye examinations', @healthId, @now, @now, 1, 0),
                    (NEWID(), 'Health Referrals', 'Referrals to specialized healthcare providers', @healthId, @now, @now, 1, 0);

                -- Residential Facility has no categories

                -- Seed Categories for Education
                INSERT INTO ServiceCategories (Id, Name, Description, ServiceTypeId, CreatedAt, UpdatedAt, IsActive, IsDeleted)
                VALUES
                    (NEWID(), 'Early Childhood Development (ECD)', 'Early learning and development programs for young children', @educationId, @now, @now, 1, 0),
                    (NEWID(), 'Support for Tertiary Education', 'Assistance and support for higher education students', @educationId, @now, @now, 1, 0);

                -- Seed Categories for Employment
                INSERT INTO ServiceCategories (Id, Name, Description, ServiceTypeId, CreatedAt, UpdatedAt, IsActive, IsDeleted)
                VALUES
                    (NEWID(), 'Job Placement', 'Direct job placement and matching services', @employmentId, @now, @now, 1, 0),
                    (NEWID(), 'Job Readiness', 'Preparation and readiness programs for employment', @employmentId, @now, @now, 1, 0);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceCategories_ServiceTypes_ServiceTypeId",
                table: "ServiceCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_ServiceTypes_ServiceTypeId",
                table: "Services");

            migrationBuilder.DropTable(
                name: "ServiceTypes");

            migrationBuilder.DropIndex(
                name: "IX_Services_IsActive_ServiceTypeId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_ServiceTypeId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_ServiceCategories_Name_ServiceTypeId",
                table: "ServiceCategories");

            migrationBuilder.DropIndex(
                name: "IX_ServiceCategories_ServiceTypeId",
                table: "ServiceCategories");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("e0c543d9-aa56-4b6f-bd65-3652f409e2d6"));

            migrationBuilder.DropColumn(
                name: "ServiceTypeId",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ServiceTypeId",
                table: "ServiceCategories");

            migrationBuilder.AddColumn<string>(
                name: "ServiceType",
                table: "Services",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FirstName", "IsActive", "LastLogin", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("bc85459c-dc86-4ddd-8e54-19feaf0656bc"), 0, "47ddd135-229e-494d-a8ba-291ac8751bcd", new DateTime(2026, 2, 20, 22, 2, 15, 270, DateTimeKind.Utc).AddTicks(4001), "admin@example.com", true, "", true, null, "", false, null, "ADMIN@EXAMPLE.COM", "ADMIN@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEDjtkUrSfssE1bitygOgVx+LaJ3w335FX4MvJb3jtjTHu9R3lIAem0i3c0DyktldkQ==", null, false, 0, "522bf9e8-ac62-4602-9a3c-20d0f8228e00", false, "admin@example.com" });

            migrationBuilder.CreateIndex(
                name: "IX_Services_IsActive_ServiceType",
                table: "Services",
                columns: new[] { "IsActive", "ServiceType" });

            migrationBuilder.CreateIndex(
                name: "IX_Services_ServiceType",
                table: "Services",
                column: "ServiceType");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCategories_Name",
                table: "ServiceCategories",
                column: "Name",
                unique: true);
        }
    }
}
