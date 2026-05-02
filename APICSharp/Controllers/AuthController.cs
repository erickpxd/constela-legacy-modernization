using System.Text;
using C__API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using Microsoft.AspNetCore.Authorization;
using C__API.Models;
using C__API.Utils;

namespace C__API.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    public class AuthController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthLoginRequestDto request)
        {
            var javaLoginUrl = $"{AppConstants.JavaApiUrl}/auth/login";

            Console.WriteLine("Teste: " + javaLoginUrl);

            var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(javaLoginUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                return Unauthorized();
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var authResponse = JsonConvert.DeserializeObject<AuthLoginResponseDto>(responseContent);

            return Ok(authResponse);
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            var javaRegisterUrl = $"{AppConstants.JavaApiUrl}/auth/register";

            var content = new StringContent(JsonConvert.SerializeObject(user), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(javaRegisterUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return BadRequest(errorContent);
            }

            var responseContent = await response.Content.ReadAsStringAsync();

            return Ok(responseContent);
        }
    }
}
