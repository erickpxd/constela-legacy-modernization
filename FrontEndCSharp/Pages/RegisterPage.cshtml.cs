using System.Net.Http;
using System.Text;
using System.Text.Json;
using Front_End_C_.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Front_End_C_.Pages
{
    public class RegisterPageModel : PageModel
    {
        private readonly HttpClient _httpClient;
        
        [BindProperty]
        public string Name { get; set; }
        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Password { get; set; }

        public RegisterPageModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public IActionResult OnGet()
        {
            var token = Request.Cookies["access_token"];
            if (!string.IsNullOrEmpty(token)) return RedirectToPage("/Index");
            return Page();
        }

        public async Task<IActionResult> OnPostRegister()
        {
            try
            {
                string url = $"{AppConstants.BaseHttpUrl}/api/Auth/register";

                var registerRequest = new
                {
                    username = Name,
                    login = Username,
                    password = Password
                };

                var jsonContent = new StringContent(
                    JsonSerializer.Serialize(registerRequest),
                    Encoding.UTF8,
                    "application/json"
                    );

                var response = await _httpClient.PostAsync(url, jsonContent);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();

                    var result = JsonSerializer.Deserialize<TokenResponse>(responseContent);

                    var token = result!.token;

                    Response.Cookies.Append("access_token", token, new CookieOptions
                    {
                        HttpOnly = true, 
                        Secure = true,
                        Expires = DateTimeOffset.UtcNow.AddHours(1),
                        SameSite = SameSiteMode.Strict
                    });

                    return RedirectToPage("/Index");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Login inválido");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Erro ao fazer o login.\n" + ex.Message);
            }

            return RedirectToPage("/LoginPage");
        }

        public class TokenResponse
        {
            public string token { get; set; }
        }
    }
}

