using DisabilityServices.Application.DTOs.Request;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Tests.Helpers
{
    public static class TestDataHelper
    {
        public static Person CreateTestPerson(string firstName = "Test", string lastName = "Person")
        {
            return new Person
            {
                Id = Guid.NewGuid(),
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = new DateTime(1990, 1, 1),
                Gender = Gender.Male,
                Province = Province.WesternCape,
                ConsentDataSharing = true,
                ConsentTimestamp = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public static CreatePersonRequest CreateTestPersonRequest(string firstName = "Test", string lastName = "Person")
        {
            return new CreatePersonRequest
            {
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = new DateTime(1990, 1, 1),
                Gender = "Male",
                Province = "Western Cape",
                ConsentDataSharing = true
            };
        }

        public static Organization CreateTestOrganization(string name = "Test Organization")
        {
            return new Organization
            {
                Id = Guid.NewGuid(),
                Name = name,
                OrganizationType = OrganizationType.Government,
                Province = Province.WesternCape,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public static ApplicationUser CreateTestUser(string email = "test@example.com")
        {
            return new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.SocialWorker,
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
        }

        public static Case CreateTestCase(Guid personId, Guid workerId, Guid organizationId)
        {
            return new Case
            {
                Id = Guid.NewGuid(),
                PersonId = personId,
                PrimaryWorkerId = workerId,
                OrganizationId = organizationId,
                Status = CaseStatus.Open,
                Priority = Priority.Medium,
                CaseSummary = "Test case summary",
                OpenedDate = DateTime.Today,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}
