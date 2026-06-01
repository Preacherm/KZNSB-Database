using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Data
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(
            DisabilityServicesDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Run any pending migrations
            if (context.Database.GetPendingMigrations().Any())
            {
                await context.Database.MigrateAsync();
            }

            // Seed roles
            await SeedRolesAsync(roleManager);

            // Seed default organization
            await SeedOrganizationsAsync(context);

            // Seed admin user
            await SeedUsersAsync(userManager, context);

            // Seed service categories
            await SeedServiceCategoriesAsync(context);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            var roles = new[] { "SuperAdmin", "OrganizationAdmin", "SocialWorker", "CaseManager", "Viewer" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid> { Name = role });
                }
            }
        }

        private static async Task SeedOrganizationsAsync(DisabilityServicesDbContext context)
        {
            // Check if organizations already exist to prevent duplicate seeding
            if (await context.Organizations.AnyAsync())
            {
                return;
            }

            var organizations = new[]
            {
                new Organization
                {
                    Id = Guid.NewGuid(),
                    Name = "Department of Social Development",
                    RegistrationNumber = "DSD-KZN-001", // Add unique registration number
                    OrganizationType = OrganizationType.Government,
                    Province = Province.KwaZuluNatal,
                    District = "National Office",
                    Municipality = "eThekwini",
                    ContactEmail = "info@dsd.kzn.gov.za",
                    ContactPhone = "+27312345678",
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedById = null, // Will be set by audit system
                    UpdatedById = null
                },
                new Organization
                {
                    Id = Guid.NewGuid(),
                    Name = "Western Cape Department of Social Development",
                    RegistrationNumber = "DSD-WC-002", // Add unique registration number
                    OrganizationType = OrganizationType.Government,
                    Province = Province.WesternCape,
                    District = "Cape Town Metro",
                    Municipality = "City of Cape Town",
                    ContactEmail = "info@dsd.wc.gov.za",
                    ContactPhone = "+27214567890",
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedById = null,
                    UpdatedById = null
                },
                new Organization
                {
                    Id = Guid.NewGuid(),
                    Name = "Gauteng Department of Social Development",
                    RegistrationNumber = "DSD-GP-003", // Add unique registration number
                    OrganizationType = OrganizationType.Government,
                    Province = Province.Gauteng,
                    District = "Johannesburg Metro",
                    Municipality = "City of Johannesburg",
                    ContactEmail = "info@dsd.gauteng.gov.za",
                    ContactPhone = "+27115678901",
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedById = null,
                    UpdatedById = null
                }
            };

            context.Organizations.AddRange(organizations);
            await context.SaveChangesAsync();
        }

        private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager, DisabilityServicesDbContext context)
        {
            // Check if users already exist
            if (await userManager.Users.AnyAsync())
            {
                return;
            }

            // Get the first organization (KwaZulu-Natal DSD)
            var nationalOrg = await context.Organizations
                .FirstOrDefaultAsync(o => o.Province == Province.KwaZuluNatal);

            if (nationalOrg == null)
            {
                throw new InvalidOperationException("No organization found for seeding admin user");
            }

            var adminUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = "admin@disabilityservices.gov.za",
                Email = "admin@disabilityservices.gov.za",
                FirstName = "System",
                LastName = "Administrator",
                Role = UserRole.SuperAdmin,
                OrganizationId = nationalOrg.Id,
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
            }
            else
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to create admin user: {errors}");
            }
        }

        private static async Task SeedServiceCategoriesAsync(DisabilityServicesDbContext context)
        {
            // Check if service categories already exist
            if (await context.ServiceCategories.AnyAsync())
            {
                return;
            }

            var categories = new[]
            {
                new Core.Entities.ServiceCategory
                {
                    Id = Guid.NewGuid(),
                    Name = "Healthcare Services",
                    Description = "Medical and rehabilitation services for persons with disabilities",
                    IsActive = true,
                    IsDeleted = false,
                    DisplayOrder = 1,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedById = null,
                    UpdatedById = null
                },
                new Core.Entities.ServiceCategory
                {
                    Id = Guid.NewGuid(),
                    Name = "Educational Support",
                    Description = "Special education and learning support services",
                    IsActive = true,
                    IsDeleted = false,
                    DisplayOrder = 2,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedById = null,
                    UpdatedById = null
                },
                new Core.Entities.ServiceCategory
                {
                    Id = Guid.NewGuid(),
                    Name = "Employment Services",
                    Description = "Job placement and vocational training services",
                    IsActive = true,
                    IsDeleted = false,
                    DisplayOrder = 3,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedById = null,
                    UpdatedById = null
                },
                new Core.Entities.ServiceCategory
                {
                    Id = Guid.NewGuid(),
                    Name = "Social Services",
                    Description = "Community support and social assistance services",
                    IsActive = true,
                    IsDeleted = false,
                    DisplayOrder = 4,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedById = null,
                    UpdatedById = null
                },
                new Core.Entities.ServiceCategory
                {
                    Id = Guid.NewGuid(),
                    Name = "Assistive Technology",
                    Description = "Devices and technology to support independent living",
                    IsActive = true,
                    IsDeleted = false,
                    DisplayOrder = 5,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedById = null,
                    UpdatedById = null
                }
            };

            context.ServiceCategories.AddRange(categories);
            await context.SaveChangesAsync();
        }
    }
}