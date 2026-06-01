using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.DTOs.Request;
using DisabilityServices.Application.Services;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Interfaces.Repositories;
using DisabilityServices.Core.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Moq;

namespace DisabilityServices.Tests.Unit.Services
{
    public class PersonServiceTests
    {
        private readonly Mock<IPersonRepository> _mockPersonRepository;
        private readonly Mock<IDataPermissionRepository> _mockDataPermissionRepository;
        private readonly Mock<IConsentService> _mockConsentService;
        private readonly Mock<IAuditService> _mockAuditService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ILogger<PersonService>> _mockLogger;
        private readonly PersonService _personService;

        public PersonServiceTests()
        {
            _mockPersonRepository = new Mock<IPersonRepository>();
            _mockDataPermissionRepository = new Mock<IDataPermissionRepository>();
            _mockConsentService = new Mock<IConsentService>();
            _mockAuditService = new Mock<IAuditService>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<PersonService>>();

            _personService = new PersonService(
                _mockPersonRepository.Object,
                _mockDataPermissionRepository.Object,
                _mockConsentService.Object,
                _mockAuditService.Object,
                _mockMapper.Object,
                _mockLogger.Object);
        }

        [Fact]
        public async Task GetPersonByIdAsync_ExistingPerson_ReturnsPersonDto()
        {
            // Arrange
            var personId = Guid.NewGuid();
            var person = new Person
            {
                Id = personId,
                FirstName = "John",
                LastName = "Doe"
            };
            var expectedDto = new PersonDto
            {
                Id = personId,
                FirstName = "John",
                LastName = "Doe"
            };

            _mockPersonRepository.Setup(r => r.GetByIdAsync(personId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(person);
            _mockMapper.Setup(m => m.Map<PersonDto>(person))
                .Returns(expectedDto);

            // Act
            var result = await _personService.GetPersonByIdAsync(personId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(personId, result.Id);
            Assert.Equal("John", result.FirstName);
            Assert.Equal("Doe", result.LastName);
        }

        [Fact]
        public async Task GetPersonByIdAsync_NonExistentPerson_ReturnsNull()
        {
            // Arrange
            var personId = Guid.NewGuid();
            _mockPersonRepository.Setup(r => r.GetByIdAsync(personId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Person?)null);

            // Act
            var result = await _personService.GetPersonByIdAsync(personId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreatePersonAsync_ValidRequest_ReturnsCreatedPerson()
        {
            // Arrange
            var request = new CreatePersonRequest
            {
                FirstName = "Jane",
                LastName = "Smith",
                DateOfBirth = new DateTime(1990, 5, 15),
                ConsentDataSharing = true
            };

            var person = new Person
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                ConsentDataSharing = request.ConsentDataSharing
            };

            var expectedDto = new PersonDto
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName,
                DateOfBirth = person.DateOfBirth,
                ConsentDataSharing = person.ConsentDataSharing
            };

            var currentUserId = Guid.NewGuid();

            _mockMapper.Setup(m => m.Map<Person>(request)).Returns(person);
            _mockPersonRepository.Setup(r => r.AddAsync(It.IsAny<Person>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(person);
            _mockMapper.Setup(m => m.Map<PersonDto>(person)).Returns(expectedDto);

            // Act
            var result = await _personService.CreatePersonAsync(request, currentUserId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedDto.FirstName, result.FirstName);
            Assert.Equal(expectedDto.LastName, result.LastName);

            _mockAuditService.Verify(a => a.LogAsync(
                "CREATE", "Persons", It.IsAny<Guid>(), currentUserId, It.IsAny<Guid>(),
                null, It.IsAny<Person>(), null, null, It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task CreatePersonAsync_DuplicateIdNumber_ThrowsInvalidOperationException()
        {
            // Arrange
            var request = new CreatePersonRequest
            {
                IdNumber = "9001015009087",
                FirstName = "Jane",
                LastName = "Smith"
            };

            var existingPerson = new Person { IdentityNumber = request.IdNumber };
            _mockPersonRepository.Setup(r => r.GetByIdNumberAsync(request.IdNumber, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingPerson);

            var currentUserId = Guid.NewGuid();

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _personService.CreatePersonAsync(request, currentUserId));
        }
    }
}
