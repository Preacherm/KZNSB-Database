using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Data
{
    public static class SeedData
    {
        public static async Task SeedSampleDataAsync(DisabilityServicesDbContext context)
        {
            if (context.Persons.Any())
                return; // Already seeded

            var org = await context.Organizations.FirstAsync(o => o.Province == Province.KwaZuluNatal);
            var user = await context.Users.FirstOrDefaultAsync(u => u.UserName == "admin@system.com");

            // Seed sample persons
            var persons = new[]
            {
                new Person
                {
                    FirstName = "John",
                    LastName = "Doe",
                    DateOfBirth = new DateTime(1985, 3, 15),
                    Gender = Gender.Male,
                    Province = Province.WesternCape,
                    District = "Cape Town",
                    Municipality = "City of Cape Town",
                    ConsentDataSharing = true,
                    ConsentTimestamp = DateTime.UtcNow,
                    CreatedBy = user,
                    DisabilityProfiles = new List<DisabilityProfile>
                    {
                        new DisabilityProfile
                        {
                            DisabilityType = "Mobility",
                            Severity = Severity.Moderate,
                            DiagnosisDate = new DateTime(2010, 6, 1),
                            DiagnosedBy = "Dr. Smith",
                            Description = "Spinal cord injury resulting in mobility limitations",
                            IsPrimary = true,
                            CreatedBy = user
                        }
                    }
                },
                new Person
                {
                    FirstName = "Jane",
                    LastName = "Smith",
                    DateOfBirth = new DateTime(1992, 8, 22),
                    Gender = Gender.Female,
                    Province = Province.WesternCape,
                    District = "Cape Town",
                    Municipality = "City of Cape Town",
                    ConsentDataSharing = true,
                    ConsentTimestamp = DateTime.UtcNow,
                    CreatedBy = user,
                    DisabilityProfiles = new List<DisabilityProfile>
                    {
                        new DisabilityProfile
                        {
                            DisabilityType = "Visual",
                            Severity = Severity.Severe,
                            DiagnosisDate = new DateTime(1995, 2, 10),
                            DiagnosedBy = "Dr. Johnson",
                            Description = "Congenital blindness",
                            IsPrimary = true,
                            CreatedBy = user
                        }
                    }
                },
                new Person
                {
                    FirstName = "Michael",
                    LastName = "Wilson",
                    DateOfBirth = new DateTime(1978, 11, 5),
                    Gender = Gender.Male,
                    Province = Province.Gauteng,
                    District = "Johannesburg",
                    Municipality = "City of Johannesburg",
                    ConsentDataSharing = false,
                    CreatedBy = user,
                    DisabilityProfiles = new List<DisabilityProfile>
                    {
                        new DisabilityProfile
                        {
                            DisabilityType = "Hearing",
                            Severity = Severity.Mild,
                            DiagnosisDate = new DateTime(2005, 9, 12),
                            DiagnosedBy = "Dr. Brown",
                            Description = "Partial hearing loss",
                            IsPrimary = true,
                            CreatedBy = user
                        }
                    }
                }
            };

            context.Persons.AddRange(persons);
            await context.SaveChangesAsync();

            // Seed sample services
            var healthcareCategory = await context.ServiceCategories
                .FirstAsync(c => c.Name == "Healthcare Services");

            var services = new[]
            {
                new Service
                {
                    Name = "Physiotherapy Services",
                    Description = "Comprehensive physiotherapy for mobility rehabilitation",
                    CategoryId = healthcareCategory.Id,
                    ProviderOrganizationId = org.Id,
                    GeographicCoverageJson = JsonSerializer.Serialize(new[] { "Western Cape", "Cape Town" }),
                    ContactInfoJson = JsonSerializer.Serialize(new Dictionary<string, string>
                    {
                        ["Phone"] = "021-555-0123",
                        ["Email"] = "physio@health.gov.za"
                    }),
                    IsActive = true,
                    CreatedBy = user
                },
                new Service
                {
                    Name = "Assistive Technology Assessment",
                    Description = "Assessment and provision of assistive devices",
                    CategoryId = healthcareCategory.Id,
                    ProviderOrganizationId = org.Id,
                   GeographicCoverageJson = JsonSerializer.Serialize(new[] { "Western Cape" }),
                    ContactInfoJson = JsonSerializer.Serialize(new Dictionary<string, string>
                    {
                        ["Phone"] = "021-555-0456",
                        ["Email"] = "assistive@health.gov.za"
                    }),
                    IsActive = true,
                    CreatedBy = user
                }
            };

            context.Services.AddRange(services);
            await context.SaveChangesAsync();
        }
    }
}
