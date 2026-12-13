using Microsoft.AspNetCore.Authentication.Negotiate;
using WindowsAuth.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate();
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.Use(async (context, next) =>
{
    await next();

    // Путь к вашему HTML файлу
    string filePath401 = "wwwroot/401.html";
    var response = context.Response;

    if (response.StatusCode == StatusCodes.Status401Unauthorized || response.StatusCode == StatusCodes.Status403Forbidden)
        if (File.Exists(filePath401) && !response.HasStarted)
        {
            // Устанавливаем заголовок Content-Type
            response.ContentType = "text/html; charset=utf-8";

            // Читаем и выводим содержимое
            string htmlContent = await File.ReadAllTextAsync(filePath401);
            await context.Response.WriteAsync(htmlContent);
        }
        else
        {
            await next(); // Если файла нет, передаем управление дальше
        }
});



app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
