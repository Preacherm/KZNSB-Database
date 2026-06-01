using Moq;
using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using DisabilityServices.Application.DTOs;
using DisabilityServices.API.Controllers;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Models.Common;
using DisabilityServices.Application.DTOs.Request;
using DisabilityServices.Core.Entities;
using Microsoft.AspNetCore.Identity;

namespace DisabilityServices.Tests.Unit.Controllers
{
    public class PersonsControllerTests
    {
        private readonly Mock<IPersonService> _mockPersonService;
        private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;
        private readonly Mock<ILogger<PersonsController>> _mockLogger;
        private readonly PersonsController _controller;

        public PersonsControllerTests()
        {
            _mockPersonService = new Mock<IPersonService>();
            var store = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(store.Object, null, null, null, null, null, null, null, null);
            _mockLogger = new Mock<ILogger<PersonsController>>();
            _controller = new PersonsController(_mockPersonService.Object, _mockUserManager.Object, _mockLogger.Object);

            // Setup user context
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())
            };
            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var principal = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            };
        }

        [Fact]
        public async Task GetPerson_ExistingId_ReturnsOkResult()
        {
            // Arrange
            var personId = Guid.NewGuid();
            var personDto = new PersonDto { Id = personId, FirstName = "John", LastName = "Doe" };

            _mockPersonService.Setup(s => s.GetPersonByIdAsync(personId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(personDto);

            // Act
            var result = await _controller.GetPerson(personId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedPerson = Assert.IsType<PersonDto>(okResult.Value);
            Assert.Equal(personId, returnedPerson.Id);
        }

        [Fact]
        public async Task GetPerson_NonExistentId_ReturnsNotFound()
        {
            // Arrange
            var personId = Guid.NewGuid();
            _mockPersonService.Setup(s => s.GetPersonByIdAsync(personId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((PersonDto?)null);

            // Act
            var result = await _controller.GetPerson(personId);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task CreatePerson_ValidRequest_ReturnsCreatedResult()
        {
            // Arrange
            var request = new CreatePersonRequest
            {
                FirstName = "Jane",
                LastName = "Smith",
                ConsentDataSharing = true
            };

            var createdPerson = new PersonDto
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                ConsentDataSharing = request.ConsentDataSharing
            };

            _mockPersonService.Setup(s => s.CreatePersonAsync(request, It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(createdPerson);

            // Act
            var result = await _controller.CreatePerson(request);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnedPerson = Assert.IsType<PersonDto>(createdResult.Value);
            Assert.Equal(createdPerson.Id, returnedPerson.Id);
        }

        [Fact]
        public async Task SearchPersons_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            var request = new PersonSearchRequest { SearchTerm = "John", Page = 1, PageSize = 10 };
            var persons = new List<PersonDto>
            {
                new PersonDto { Id = Guid.NewGuid(), FirstName = "John", LastName = "Doe" }
            };
            var pagedResult = new PagedResult<PersonDto>
            {
                Items = persons,
                TotalCount = 1,
                Page = 1,
                PageSize = 10
            };

            _mockPersonService.Setup(s => s.SearchPersonsAsync(request, It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.SearchPersons(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedResult = Assert.IsType<PagedResult<PersonDto>>(okResult.Value);
            Assert.Single(returnedResult.Items);
        }
    }
}
