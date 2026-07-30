using Compartilhar.Models;
using Compartilhar.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Resend;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 104857600; // 100 MB
});



builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Doadores/Login";
        options.LogoutPath = "/Doadores/Logout";
        options.AccessDeniedPath = "/Home/Privacy";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
    });

builder.Services.AddOptions();
builder.Services.AddHttpClient<ResendClient>();

builder.Services.Configure<ResendClientOptions>(o =>
{
    //desativado temporariamente para evitar dependencia do Resend em desenvolvimento
    //o.ApiToken = builder.Configuration["Resend:ApiToken"];
});

builder.Services.AddTransient<IResend, ResendClient>();

builder.Services.AddTransient<IEmailSender, ResendEmailSender>();    

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Landing}/{action=Index}/{id?}");


using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();

        var emailTeste = "doador.teste@compartilhar.local";
        var cnpjTeste = "00123456000199"; 
        if (!db.TabelaDoadores.Any(d => d.Email == emailTeste || d.CNPJ == cnpjTeste))
        {
            db.TabelaDoadores.Add(new Doador
            {
                NomeEstabelecimento = "Doador Teste",
                Email = emailTeste,
                CNPJ = cnpjTeste,
                Telefone = "(31) 90000-0000",
                Endereco = "Rua Teste, 123",
                Bairro = "Centro",
                Cidade = "Testelândia",
                Descricao = "Conta de teste para login",
                HorarioAbertura = new TimeSpan(8, 0, 0),
                HorarioFechamento = new TimeSpan(18, 0, 0),
                Senha = BCrypt.Net.BCrypt.HashPassword("Senha@123")
            });
            db.SaveChanges();
        }
    }
    catch (Exception)
    {
    }
}


app.Run();
