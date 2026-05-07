using System.Net.Http.Headers;
using System.Text.Json;
using Front_End_C_.Models;
using Front_End_C_.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Front_End_C_.Pages
{
    public class PostDetailsModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public PostDto Post { get; set; } = new();
        public bool UserHasLiked { get; set; } = false;
        public string LoggedUsername { get; set; } = "";

        public PostDetailsModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var token = Request.Cookies["access_token"];
            if (string.IsNullOrEmpty(token)) return RedirectToPage("/LoginPage");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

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

            var response = await _httpClient.GetAsync($"{AppConstants.BaseHttpsUrl}/api/Posts/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<PostDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (result != null)
            {
                Post = result;
                UserHasLiked = Post.LikedBy.Contains(LoggedUsername);
            }

            return Page();
        }
        //Tive que mudar o funcionamento deste para ao invés de ser usado com forms ser usado como fetch AJAX JS para que eu bloqueie a interação de att pagina
        public async Task<IActionResult> OnPostLikeAsync(int id)
        {
            var token = Request.Cookies["access_token"];
            if (string.IsNullOrEmpty(token)) return RedirectToPage("/LoginPage");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            await _httpClient.PostAsync($"{AppConstants.BaseHttpsUrl}/api/Posts/{id}/like", null);
            return RedirectToPage(new { id });
        }
    }
}
