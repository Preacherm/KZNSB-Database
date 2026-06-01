using DisabilityServices.Infrastructure.Repositories;
using DisabilityServices.Tests.Fixtures;
using DisabilityServices.Tests.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace DisabilityServices.Tests.Unit.Repositories
{
    [Collection("Database collection")]
    public class PersonRepositoryTests
    {
        private readonly DatabaseFixture _fixture;
        private readonly PersonRepository _repository;

        public PersonRepositoryTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
            _repository = new PersonRepository(_fixture.Context);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingPerson_ReturnsPerson()
        {
            // Arrange
            var person = TestDataHelper.CreateTestPerson();
            _fixture.Context.Persons.Add(person);
            await _fixture.Context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByIdAsync(person.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(person.Id, result.Id);
            Assert.Equal(person.FirstName, result.FirstName);
        }

        [Fact]
        public async Task SearchAsync_WithSearchTerm_ReturnsMatchingPersons()
        {
            // Arrange
            var person1 = TestDataHelper.CreateTestPerson("John", "Doe");
            var person2 = TestDataHelper.CreateTestPerson("Jane", "Smith");
            var person3 = TestDataHelper.CreateTestPerson("Bob", "Johnson");

            _fixture.Context.Persons.AddRange(person1, person2, person3);
            await _fixture.Context.SaveChangesAsync();

            // Act
            var results = await _repository.SearchAsync("John");

            // Assert
            Assert.Single(results);
            Assert.Equal("John", results.First().FirstName);
        }

        [Fact]
        public async Task GetByConsentStatusAsync_WithConsent_ReturnsOnlyConsentedPersons()
        {
            // Arrange
            var consentedPerson = TestDataHelper.CreateTestPerson();
            consentedPerson.ConsentDataSharing = true;

            var nonConsentedPerson = TestDataHelper.CreateTestPerson("Jane", "Smith");
            nonConsentedPerson.ConsentDataSharing = false;

            _fixture.Context.Persons.AddRange(consentedPerson, nonConsentedPerson);
            await _fixture.Context.SaveChangesAsync();

            // Act
            var results = await _repository.GetByConsentStatusAsync(true);

            // Assert
            Assert.Single(results);
            Assert.True(results.First().ConsentDataSharing);
        }
    }

}
