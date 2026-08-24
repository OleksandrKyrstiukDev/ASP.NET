using Laboratory_4.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DbPizzeria>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("PizzeriaDb"),
        new MySqlServerVersion(new Version(10, 4, 32))
    ));

builder.Services.AddRazorPages();
builder.Services.AddControllers();
builder.Services.AddHttpClient("API", client =>
{
    client.BaseAddress = new Uri("https://localhost:7111/");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.MapRazorPages();

app.Run();