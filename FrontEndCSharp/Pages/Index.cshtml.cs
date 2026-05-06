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

        public string LoggedUsername { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var token = Request.Cookies["access_token"];
            if (string.IsNullOrEmpty(token)) return RedirectToPage("/LoginPage");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // Busca o nome do usuário logado
            var userResponse = await _httpClient.GetAsync($"{AppConstants.BaseHttpsUrl}/api/Posts/me");
            if (userResponse.IsSuccessStatusCode)
            {
                var jsonUser = await userResponse.Content.ReadAsStringAsync();
                var user = JsonSerializer.Deserialize<UserInfo>(jsonUser, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                LoggedUsername = user?.IdentityName ?? "";
            }

            // Busca os posts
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
            return Page();
        }

        public class UserInfo
        {
            public string IdentityName { get; set; }
            public object Claims { get; set; }
        }


        public async Task<IActionResult> OnPostLikeAsync(int id)
        {
            var token = Request.Cookies["access_token"];
            if (string.IsNullOrEmpty(token)) return RedirectToPage();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            await _httpClient.PostAsync($"{AppConstants.BaseHttpsUrl}/api/Posts/{id}/like", null);

            return RedirectToPage();

        }


        
        public class PostDto
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Content { get; set; }
            public string Username { get; set; }
            public DateTime CreatedAt { get; set; }
            public List<string> LikedBy { get; set; } = new();
        }
    }
}
