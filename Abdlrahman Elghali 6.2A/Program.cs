using Abdlrahman_Elghali_6._2A.Services.DocumentGeneration;
using Abdlrahman_Elghali_6._2A.Services.DocumentStorage;
using DataAccess;
using Domain;
using Microsoft.EntityFrameworkCore;
using PdfSharp.Fonts;


GlobalFontSettings.FontResolver = new WindowsFontResolver();

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<EventFlowDbContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services.AddScoped<IEventRepository, EventDbRepository>();


builder.Services.AddKeyedScoped<IDocumentStorage, NoSaveDocumentStorage>("NoSave");
builder.Services.AddKeyedScoped<IDocumentStorage, HostedDocumentStorage>("Hosted");

var storageMode = builder.Configuration["DocumentStorageMode"] ?? "NoSave";
builder.Services.AddScoped<IDocumentStorage>(sp =>
    sp.GetRequiredKeyedService<IDocumentStorage>(storageMode));


builder.Services.AddScoped<EventDocumentFactory>();
builder.Services.AddScoped<DocumentGenerationService>();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();






app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();





app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Events}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();