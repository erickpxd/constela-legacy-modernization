using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Front_End_C_.Pages
{
    public class logoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            Response.Cookies.Delete("access_token");
            return RedirectToPage("/Index");
        }
    }
}
