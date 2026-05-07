using Front_End_C_.Pages;
using Front_End_C_.Utils;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddHttpClient<LoginPageModel>();
builder.Services.AddHttpClient<IndexModel>();

builder.WebHost.UseUrls("http://*:7193", "https://*:7194");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

Console.WriteLine("http: " + AppConstants.BaseHttpUrl + " https: " + AppConstants.BaseHttpsUrl);  

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
