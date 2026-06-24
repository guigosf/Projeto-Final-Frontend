using Blazored.LocalStorage;
using Projeto_Final_Frontend.Components;
using Projeto_Final_Frontend.Services;

var builder = WebApplication.CreateBuilder(args);

// Configurar HttpClient com a base da API
builder.Services.AddScoped(sp => new HttpClient
{
    // XYZ --> Seu endereço base da API com / no final
    BaseAddress = new Uri("https://XYZ.azurewebsites.net/")
});

// Inicialização da classe para o uso em outras classes
builder.Services.AddScoped<UsuarioServices>();
builder.Services.AddScoped<ResponsavelService>();
builder.Services.AddBlazoredLocalStorage();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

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

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
