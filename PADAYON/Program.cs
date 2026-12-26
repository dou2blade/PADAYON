using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using PADAYON.Data;
using PADAYON.Models;
using PADAYON.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");
builder.Services
    .AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<PadayonContext>()
    .AddDefaultTokenProviders();
if (builder.Environment.IsDevelopment())
{
    // Keep the existing local demo credentials usable without weakening production's password policy.
    builder.Services.Configure<IdentityOptions>(options =>
        options.Password.RequireNonAlphanumeric = false);
}
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});
var connectionString = builder.Configuration.GetConnectionString("PadayonContext")
    ?? throw new InvalidOperationException("Missing PadayonContext connection string.");
builder.Services.AddDbContext<PadayonContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IPortalService, PortalService>();
builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();
builder.Services.AddScoped<ISupportTicketService, SupportTicketService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();
app.UseStatusCodePages();
if (!app.Environment.IsDevelopment())
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.MapStaticAssets();

app.MapControllers();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();

if (app.Environment.IsDevelopment())
{
    await DevelopmentDataSeeder.SeedAsync(app.Services, app.Configuration);
}

app.Run();
