using ComputerRazorPages;
using ComputerRazorPages.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity.UI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<ComputerRazorPagesContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ComputerRazorPagesContext") ?? throw new InvalidOperationException("Connection string 'ComputerRazorPagesContext' not found.")));

// Add Identity with default UI and EntityFramework stores
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireNonAlphanumeric = false;
})
    .AddRoles<IdentityRole>() // <--- THẦY ĐÃ THÊM DÒNG NÀY ĐỂ KÍCH HOẠT QUYỀN
    .AddErrorDescriber<CustomIdentityErrorDescriber>()
    .AddEntityFrameworkStores<ComputerRazorPagesContext>();

builder.Services.AddTransient<IEmailSender, EmailSender>();
var app = builder.Build();

// Ensure database migrations are applied and then seed data in development
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ComputerRazorPagesContext>();
        // Apply any pending migrations so the database schema matches the model (adds PosterUrl/VideoUrl)
        context.Database.Migrate();

        SeedData.Initialize(services);
    }
    catch (Exception ex)
    {
        // ignore seed/migration errors for now but log to console
        Console.WriteLine("Startup DB error: " + ex.Message);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Force response charset to UTF-8 for text/* responses when missing - helps browser interpret page encoding
app.Use(async (context, next) =>
{
    await next();

    var contentType = context.Response.ContentType;
    if (!string.IsNullOrEmpty(contentType) && contentType.StartsWith("text/", StringComparison.OrdinalIgnoreCase) && !contentType.Contains("charset", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.ContentType = contentType + "; charset=utf-8";
    }
});

// Middleware: merge anonymous WatchLog/Favorite into authenticated user's account on first request
app.Use(async (context, next) =>
{
    if (context.User?.Identity?.IsAuthenticated == true)
    {
        var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId))
        {
            var cookieKey = "merged_" + userId;
            if (!context.Request.Cookies.ContainsKey(cookieKey))
            {
                // perform merge
                using var scope = context.RequestServices.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ComputerRazorPagesContext>();

                // move watchlogs
                var anonLogs = db.WatchLog.Where(w => w.UserId == null).ToList();
                foreach (var a in anonLogs)
                {
                    // if user already has a log for same movie, keep the most recent progress
                    var existing = db.WatchLog.FirstOrDefault(w => w.UserId == userId && w.MovieId == a.MovieId);
                    if (existing == null)
                    {
                        a.UserId = userId;
                        db.Update(a);
                    }
                    else
                    {
                        // keep the one with larger ProgressSeconds or later LastViewed
                        if (a.ProgressSeconds > existing.ProgressSeconds || a.LastViewed > existing.LastViewed)
                        {
                            existing.ProgressSeconds = a.ProgressSeconds;
                            existing.LastViewed = a.LastViewed;
                            existing.Status = a.Status;
                            db.Update(existing);
                        }
                        db.Remove(a);
                    }
                }

                db.SaveChanges();

                // set cookie to avoid repeating merge
                context.Response.Cookies.Append(cookieKey, "1", new Microsoft.AspNetCore.Http.CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(30) });
            }
        }
    }

    await next();
});

app.MapRazorPages();

// =======================================================
// NGHI THỨC PHONG TƯỚC ADMIN TỰ ĐỘNG (THẦY ĐẶT Ở ĐÂY)
// =======================================================
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.RoleManager<Microsoft.AspNetCore.Identity.IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<Microsoft.AspNetCore.Identity.IdentityUser>>();

    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new Microsoft.AspNetCore.Identity.IdentityRole("Admin"));
    }

    var adminUser = await userManager.FindByEmailAsync("admin@gmail.com");
    if (adminUser != null)
    {
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}
// =======================================================

app.Run();
