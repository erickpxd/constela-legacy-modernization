using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Net.Http.Json;
using Front_End_C_.Utils;

namespace Front_End_C_.Pages
{
    public class CreatePostPage : PageModel
    {
        private readonly HttpClient _httpClient;

        public CreatePostPage(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [BindProperty]
        public string Title { get; set; }

        [BindProperty]
        public string Content { get; set; }

        [BindProperty]
        public string Topic { get; set; }

        public IActionResult OnGet()
        {
            var token = Request.Cookies["access_token"];
            if (string.IsNullOrEmpty(token))
            {
                TempData["ErrorMessage"] = "Você precisa estar logado para criar um post.";
                return RedirectToPage("/LoginPage");
            }

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            var username = jwtToken.Claims
                .FirstOrDefault(c =>
                    c.Type == ClaimTypes.Name ||
                    c.Type == "username" ||
                    c.Type == "sub"
                )?.Value;

            if (string.IsNullOrEmpty(username))
            {
                TempData["ErrorMessage"] = "Usuário inválido no token.";
                return RedirectToPage("/LoginPage");
            }

            ViewData["Username"] = username;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var token = Request.Cookies["access_token"];
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/LoginPage");

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            var username = jwtToken.Claims
                .FirstOrDefault(c =>
                    c.Type == ClaimTypes.Name ||
                    c.Type == "username" ||
                    c.Type == "sub"
                )?.Value;

            if (string.IsNullOrEmpty(username))
            {
                TempData["ErrorMessage"] = "Usuário inválido no token.";
                return RedirectToPage("/LoginPage");
            }

            if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(Content) || string.IsNullOrWhiteSpace(Topic))
            {
                ModelState.AddModelError(string.Empty, "Todos os campos são obrigatórios.");
                return Page();
            }

            var post = new
            {
                Title,
                Content,
                Topic,
                Username = username
            };

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{AppConstants.BaseHttpsUrl}/api/Posts", post);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Post criado com sucesso!";
                    return RedirectToPage("/Index");
                }

                var errorMsg = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, $"Erro ao criar post: {errorMsg}");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Erro inesperado: {ex.Message}");
            }

            return Page();
        }
    }
}
