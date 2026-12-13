using Common.Interfaces;
using Common.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using DataAccess.Repositories;
using EventFlow.Services.DocumentStorage;
using EventFlow.Services.DocumentGeneration;
using QuestPDF;
using QuestPDF.Infrastructure;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<EventDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllersWithViews();

// provides an eventrepository whenever ieventrepository is requested
// registers the repo for dependency injection
builder.Services.AddScoped<IEventRepository, EventDbRepository>();

string? documentStorage = builder.Configuration["DocumentStorage"];

if(documentStorage == "NoSave")
{
    builder.Services.AddScoped<IDocumentStorage, NoSaveDocumentStorage>();
}
else if (documentStorage == "Hosted")
{
    builder.Services.AddScoped<IDocumentStorage, HostedDocumentStorage>();
}
else
{
    throw new InvalidOperationException("Invalid Configuration");
}

builder.Services.AddScoped<DocumentGenerationService>();
builder.Services.AddScoped<EventDocumentFactory>();

QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

//kraj
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Events}/{action=Index}/{id?}");

app.Run();
