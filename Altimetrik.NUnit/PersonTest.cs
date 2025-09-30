using AltimetrikWebApi.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace Altimetrik.NUnit
{
    [TestFixture]
    public class PersonTests
    {

        private WebApplicationFactory<Program> _factory;
        private HttpClient _httpClient;
        private Person _person1;
        private Person _person2;

        [SetUp]
        public void Setup()
        {
            _factory = new WebApplicationFactory<Program>();
            _httpClient = _factory.CreateClient();

            _person1 = new Person() { Id = 0, Name = "john", Address = "new york", DateOfBirth = DateTime.Now, Active = true };
            _person2 = new Person() { Id = 0, Name = "beth", Address = "boston", DateOfBirth = DateTime.Now, Active = true };
        }

        [TearDown]
        public void Teardown()
        {
            _httpClient?.Dispose();
            _factory?.Dispose();
        }

        [Test]
        public async Task Add()
        {
            // Arrange
            // ...

            // Act
            var response = await _httpClient.PostAsJsonAsync("/api/add", _person1);

            // Assert
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);

            var created = await response.Content.ReadFromJsonAsync<Person>();
            Assert.NotNull(created);
            Assert.AreEqual(_person1.Name, created.Name);
            Assert.AreEqual(_person1.Address, created.Address);
        }

        [Test]
        public async Task GetAll()
        {
            // Arrange
            await _httpClient.PostAsJsonAsync("/api/add", _person1);
            await _httpClient.PostAsJsonAsync("/api/add", _person2);

            // Act
            var response = await _httpClient.GetAsync("/api/getall");

            // Assert
            response.EnsureSuccessStatusCode();
            var people = await response.Content.ReadFromJsonAsync<List<Person>>();
            Assert.IsNotEmpty(people);
        }

        [Test]
        public async Task GetById()
        {
            // Arrange
            await _httpClient.PostAsJsonAsync("/api/add", _person1);
            var responseCreated = await _httpClient.PostAsJsonAsync("/api/add", _person2);
            var created = await responseCreated.Content.ReadFromJsonAsync<Person>();

            // Act
            var response = await _httpClient.GetAsync($"/api/getbyid/{created.Id}");

            // Assert
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var personFound = await response.Content.ReadFromJsonAsync<Person>();
            Assert.NotNull(personFound);
            Assert.AreEqual(_person2.Name, created.Name);
            Assert.AreEqual(_person2.Address, created.Address);
        }

        [Test]
        public async Task GetByIdNotFound()
        {
            // Arrange
            await _httpClient.PostAsJsonAsync("/api/add", _person1);
            await _httpClient.PostAsJsonAsync("/api/add", _person2);
            int id = -1;

            // Act
            var response = await _httpClient.GetAsync($"/api/getbyid/{id}");

            // Assert
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

    }
}