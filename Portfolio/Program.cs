using Microsoft.AspNetCore.Authentication.Cookies;
using portfolio.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Data layer: one connection source, one repository class per table.
builder.Services.AddSingleton<Db>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectImageRepository, ProjectImageRepository>();

// Editor sign-in (extra credit). The password comes from user-secrets, never from the repo.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/Account/Login";
        o.ExpireTimeSpan = TimeSpan.FromHours(4);
        o.Cookie.Name = "ghostace.editor";
    });

var app = builder.Build();

app.UseExceptionHandler("/Home/Error");                                // friendly page for anything unexpected
app.UseStatusCodePagesWithReExecute("/Home/Status", "?code={0}");      // friendly 404 etc.
if (!app.Environment.IsDevelopment()) app.UseHsts();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Editor side lives under /Editor/...
app.MapControllerRoute("editor-courses", "Editor/Courses/{action=Index}/{id?}", new { controller = "EditorCourses" });
app.MapControllerRoute("editor-projects", "Editor/Projects/{action=Index}/{id?}", new { controller = "EditorProjects" });
app.MapControllerRoute("editor-images", "Editor/Images/{action=Index}/{id?}", new { controller = "EditorImages" });
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

app.Run();