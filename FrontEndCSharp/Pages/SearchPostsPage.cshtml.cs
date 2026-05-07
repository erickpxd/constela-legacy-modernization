using Front_End_C_.Utils;
using Front_End_C_.Models;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Front_End_C_.Pages
{
    public class SearchPostsPageModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public List<PostDto> Results { get; set; } = new();
        public string LoggedUsername { get; set; }

        public SearchPostsPageModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IActionResult> OnGetAsync(string query, string category)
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

            var url = $"{AppConstants.BaseHttpsUrl}/api/Posts/search?";

            if (!string.IsNullOrWhiteSpace(query))
                url += $"query={Uri.EscapeDataString(query)}&";

            if (!string.IsNullOrWhiteSpace(category))
                url += $"category={Uri.EscapeDataString(category)}";

            var response = await _httpClient.GetAsync(url.TrimEnd('&'));
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                Results = JsonSerializer.Deserialize<List<PostDto>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<PostDto>();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostLikeAsync(int id)
        {
            var token = Request.Cookies["access_token"];
            if (string.IsNullOrEmpty(token)) return RedirectToPage();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PostAsync($"{AppConstants.BaseHttpsUrl}/api/Posts/{id}/like", null);

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<LikeResponseDto>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new JsonResult(new
                {
                    newLikeCount = result.NewLikeCount,
                    userHasLiked = result.UserHasLiked
                });
            }
            return new JsonResult(new { success = false });
        }
    }
}
