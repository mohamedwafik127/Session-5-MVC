using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Mapping;
using WebApplication1.Repos.MemberRepos;
using WebApplication1.Repos.MembershipRepos;
using WebApplication1.Repos.PlanRepos;
using WebApplication1.Repos.SessionRepos;
using WebApplication1.Repos.TrainerRepos;
using WebApplication1.Services.Classes;
using WebApplication1.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<GymDBcontext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IplanRepo, PlanRepo>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<IMemberRepo, MemberRepo>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<ISessionRepo, SessionRepo>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<ITrainerRepo, TrainerRepo>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<IMembershipRepo, MembershipRepo>();
builder.Services.AddScoped<IMembershipService, MembershipService>();
builder.Services.AddScoped<IAttachmentService, AttachmentService>();

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfile>();
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<GymDBcontext>();
        await context.Database.MigrateAsync();
        await DataSeeder.SeedAsync(context, Path.Combine(app.Environment.ContentRootPath, "Data", "Seed"));
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Migration or seeding failed.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();