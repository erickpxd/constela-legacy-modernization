using System.Net.Http.Headers;
using System.Text.Json;
using C__API.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Front_End_C_.Pages
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public List<PostDto> Posts { get; set; } = new();

        public IndexModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task OnGetAsync()
        {
            var token = Request.Cookies["access_token"];

            if (string.IsNullOrEmpty(token))
                return;

            Console.WriteLine($"Authorization header: Bearer {token}");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync($"{AppConstants.BaseHttpsUrl}/api/Posts");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<List<PostDto>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (result != null)
                    Posts = result;
            }
        }

        public class PostDto
        {
            public string Title { get; set; }
            public string Content { get; set; }
            public string Username { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }
}
