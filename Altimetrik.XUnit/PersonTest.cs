using AltimetrikWebApi.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace Altimetrik.XUnit
{
    public class PersonTest : IClassFixture<WebApplicationFactory<Program>>
    {

        private readonly HttpClient _httpClient;
        private readonly Person _person1;
        private readonly Person _person2;

        public PersonTest(WebApplicationFactory<Program> applicationFactory)
        {
            _httpClient = applicationFactory.CreateClient();

            _person1 = new Person() { Id = 0, Name = "john", Address = "new york", DateOfBirth = DateTime.Now, Active = true };
            _person2 = new Person() { Id = 0, Name = "beth", Address = "boston", DateOfBirth = DateTime.Now, Active = true };
        }

        [Fact]
        public async Task Add()
        {
            // Arrange
            // ...

            // Act
            var response = await _httpClient.PostAsJsonAsync("/api/add", _person1);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var created = await response.Content.ReadFromJsonAsync<Person>();
            Assert.NotNull(created);
            Assert.Equal(_person1.Name, created.Name);
            Assert.Equal(_person1.Address, created.Address);
        }

        [Fact]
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
            Assert.NotEmpty(people);
        }

        [Fact]
        public async Task GetById()
        {
            // Arrange
            await _httpClient.PostAsJsonAsync("/api/add", _person1);
            var responseCreated = await _httpClient.PostAsJsonAsync("/api/add", _person2);
            var created = await responseCreated.Content.ReadFromJsonAsync<Person>();

            // Act
            var response = await _httpClient.GetAsync($"/api/getbyid/{created.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var personFound = await response.Content.ReadFromJsonAsync<Person>();
            Assert.NotNull(personFound);
            Assert.Equal(_person2.Name, created.Name);
            Assert.Equal(_person2.Address, created.Address);
        }

        [Fact]
        public async Task GetByIdNotFound()
        {
            // Arrange
            await _httpClient.PostAsJsonAsync("/api/add", _person1);
            await _httpClient.PostAsJsonAsync("/api/add", _person2);
            int id = -1;

            // Act
            var response = await _httpClient.GetAsync($"/api/getbyid/{id}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
