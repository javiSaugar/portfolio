using Portfolio.Services;

var builder = WebApplication.CreateBuilder(args);

// Plataformas como Render o Railway indican el puerto en la variable PORT.
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IProjectService, ProjectService>();
builder.Services.AddSingleton<IContactService, ContactService>();
builder.Services.AddResponseCompression();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/error", "?code={0}");
app.UseResponseCompression();
app.UseStaticFiles();
app.UseRouting();

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
