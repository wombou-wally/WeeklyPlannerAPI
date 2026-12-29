using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;
using WeeklyPlanner.Data;
using WeeklyPlanner.EndPoints;
using WeeklyPlanner.Models;
using WeeklyPlanner.Services.Tokens;
using WeeklyPlanner.Services.Notifications;
using WeeklyPlanner.Services.ExternalLogins;
using WeeklyPlanner.Services.Emails;
using WeeklyPlanner.Worker;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<WeeklyDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
//Create Token
builder.Services.AddScoped<ITokenService, TokenService>();
//Login serervice
builder.Services.AddScoped<IExternalLoginServices, ExternalLoginServices>();
builder.Services.AddIdentity<User, IdentityRole<Guid>>(options =>
        {
            options.SignIn.RequireConfirmedEmail = true;
        }).AddEntityFrameworkStores<WeeklyDbContext>().AddDefaultTokenProviders();
//Jwt tokken
builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
        ValidateLifetime = true
    };
    //SetupGoogleOauth
}).AddGoogle(option =>
{
    option.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
    option.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
    option.SignInScheme = IdentityConstants.ExternalScheme;
    //setupGithub
}).AddGitHub(options =>
{
    options.ClientId = builder.Configuration["Authentication:Github:ClientId"]!;
    options.ClientSecret = builder.Configuration["Authentication:Github:ClientSecret"]!;
    options.SignInScheme = IdentityConstants.ExternalScheme;
    options.Scope.Add("user:email");
});
//Http-only
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Events.OnRedirectToLogin = responce =>
    {
        responce.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = response =>
    {
        response.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});
//Email service
builder.Services.AddScoped<IEmailService, EmailService>();
//Worker
builder.Services.AddHostedService<ReminderWorker>();
//Notification sender
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<INotificationSender, EmailNotificationSender>();
//builder.Services.AddScoped<INotificationSender, ConsoleNotificationSender>();
builder.Services.AddCors(options => options.AddPolicy("client", policy => policy.WithOrigins("https://localhost:5173").AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.UseCors("client");
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapReminderEndpoints();

app.Run();
