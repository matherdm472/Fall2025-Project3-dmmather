using Microsoft.EntityFrameworkCore;
using Fall2025_Project3_dmmather.Data;
using Fall2025_Project3_dmmather.Services;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

var azureConnectionString = builder.Configuration.GetConnectionString("AzureConnection") ??
    throw new InvalidOperationException("Connection string 'AzureConnection' not found. Ensure it is set in your Secrets Manager.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(azureConnectionString,
        sqlServerOptionsAction: sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        }
    ));

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddScoped<AzureAIService>();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.MapStaticAssets();

app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();