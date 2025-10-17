using System.Net.Http.Json;
using Xunit;
using JwtAuthDemo.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace JwtAuthDemo.Tests
{
    public class AuthTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public AuthTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Login_And_Get_Secure_Data_Should_Succeed()
        {
            // 1. Login
            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", 
                new LoginRequest { UserName = "admin", Password = "password123" });

            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var json = await loginResponse.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            var token = json["token"];

            // 2. Call secure endpoint
            _client.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var secureResponse = await _client.GetAsync("/api/secure/data");

            Assert.Equal(HttpStatusCode.OK, secureResponse.StatusCode);

            var data = await secureResponse.Content.ReadAsStringAsync();
            Assert.Contains("Hello admin", data);
        }
    }
}