using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Front_End_C_.Utils;

namespace Front_End_C_.Pages;

public class MyPosts : PageModel
{
    private readonly HttpClient _httpClient;

    public List<PostDto> UserPosts { get; set; } = new();

    public MyPosts(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task OnGetAsync()
    {
        var token = Request.Cookies["access_token"];

        if (string.IsNullOrEmpty(token))
            return;

        // Extrair o username do token JWT de forma compatível
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        var username = jwtToken.Claims
            .FirstOrDefault(c =>
                c.Type == ClaimTypes.Name ||
                c.Type == "username" ||
                c.Type == "sub"
            )?.Value;

        if (string.IsNullOrEmpty(username))
            return;

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.GetAsync($"{AppConstants.BaseHttpsUrl}/api/posts/user/{username}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<List<PostDto>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (result != null)
                UserPosts = result;
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var token = Request.Cookies["access_token"];

        if (string.IsNullOrEmpty(token))
            return RedirectToPage(); // Ou redireciona para a página de login

        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        var username = jwtToken.Claims
            .FirstOrDefault(c =>
                c.Type == ClaimTypes.Name ||
                c.Type == "username" ||
                c.Type == "sub"
            )?.Value;

        if (string.IsNullOrEmpty(username))
            return RedirectToPage();

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Realiza a requisição para deletar o post
        var response = await _httpClient.DeleteAsync($"{AppConstants.BaseHttpsUrl}/api/posts/{id}");

        if (response.IsSuccessStatusCode)
        {
            // Após deletar com sucesso, recarrega os posts
            return RedirectToPage(); // Ou pode usar OnGetAsync para recarregar os dados
        }
    
        // Caso haja algum erro, pode exibir uma mensagem ou retornar algo adequado
        return RedirectToPage();
    }

    
    public class PostDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}