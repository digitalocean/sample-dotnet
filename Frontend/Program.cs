using System.Text.RegularExpressions;
using GettingStarted.Data;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<GettingStartedMovieContext>(options =>
{    
    // DigitalOcean App Platform
    var match = Regex.Match(System.Environment.GetEnvironmentVariable("DATABASE_URL") ?? "", @"postgresql(?:ql)?://([^:]+):([^@]+)@([^:]+):(\d+)/([^?]+)");
    var connectionString = $"Host={match.Groups[3]};Port={match.Groups[4]};Username={match.Groups[1]};Password={match.Groups[2]};Database={match.Groups[5]};SSL Mode=Require;Trust Server Certificate=true";
    options.UseNpgsql(connectionString);
});

var app = builder.Build();

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();

app.Run();
