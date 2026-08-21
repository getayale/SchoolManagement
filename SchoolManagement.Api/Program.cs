using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

using SchoolManagement.Application.Auth;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Common.Validators;
using SchoolManagement.Application.Common.Behaviors;
using SchoolManagement.Application.Admin.Queries;

using SchoolManagement.Infrastructure.Identity;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Infrastructure.Services;
using SchoolManagement.Infrastructure.Email;

using SchoolManagement.Api.ExceptionHandling;
using SchoolManagement.Api.Middleware;

using System.Text;

using MediatR;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseWebRoot("wwwroot");

// ============================================================
// Controllers
// ============================================================

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var correlationId =
                context.HttpContext.Items["X-Correlation-Id"]
                    ?.ToString()
                ?? context.HttpContext.TraceIdentifier;

            context.HttpContext.Response.Headers["X-Correlation-Id"] =
                correlationId;

            var problemDetails = new ValidationProblemDetails(
                context.ModelState)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation failed.",
                Detail = "One or more fields contain invalid values.",
                Instance = context.HttpContext.Request.Path
            };

            problemDetails.Extensions["correlationId"] =
                correlationId;

            return new BadRequestObjectResult(problemDetails);
        };
    });


// ============================================================
// Exception Handling
// ============================================================

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


// ============================================================
// PostgreSQL + Entity Framework Core
// ============================================================

builder.Services.AddDbContext<SchoolManagementDbContext>(
    options =>
        options.UseNpgsql(
            builder.Configuration.GetConnectionString(
                "DefaultConnection")));


// ============================================================
// ASP.NET Core Identity
// ============================================================

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
    {
        // Password rules
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;

        // User rules
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<SchoolManagementDbContext>()
    .AddDefaultTokenProviders();


// ============================================================
// Password Reset Token Configuration
// ============================================================


builder.Services.Configure<DataProtectionTokenProviderOptions>(
    options =>
    {
        options.TokenLifespan = TimeSpan.FromHours(1);
    });


// ============================================================
// Application Services
// ============================================================

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<
    IIdentityService,
    IdentityService>();
    
   builder.Services.AddScoped<IAcademicYearService, AcademicYearService>();
   builder.Services.AddScoped<ISemesterService,SemesterService>();

builder.Services.AddScoped<
    IStudentService,
    StudentService>();
builder.Services.AddScoped<IGradeService, GradeService>();
builder.Services.AddScoped<
    IEmailService,
    EmailService>();
    builder.Services.AddScoped<
    IStudentDocumentService,
    StudentDocumentService>();

builder.Services.AddScoped<
    IFileStorageService,
    FileStorageService>();
// ============================================================
// JWT Configuration
// ============================================================

var jwtKey =
    builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "JWT Key is not configured.");

var jwtIssuer =
    builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "JWT Issuer is not configured.");

var jwtAudience =
    builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "JWT Audience is not configured.");


// ============================================================
// JWT Authentication
// ============================================================

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)),

                ClockSkew = TimeSpan.Zero
            };
    });


// ============================================================
// OpenAPI
// ============================================================

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer(
        (document, context, cancellationToken) =>
        {
            document.Components ??=
                new Microsoft.OpenApi.OpenApiComponents();

            document.Components.SecuritySchemes ??=
                new Dictionary<
                    string,
                    Microsoft.OpenApi.IOpenApiSecurityScheme>();

            document.Components.SecuritySchemes["Bearer"] =
                new Microsoft.OpenApi.OpenApiSecurityScheme
                {
                    Type =
                        Microsoft.OpenApi.SecuritySchemeType.Http,

                    Scheme = "bearer",

                    BearerFormat = "JWT"
                };

            return Task.CompletedTask;
        });
});


// ============================================================
// FluentValidation
// ============================================================

builder.Services.AddValidatorsFromAssembly(
    typeof(CreateStudentCommandValidator).Assembly);


// ============================================================
// MediatR
// ============================================================

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(
        typeof(GetUsersQuery).Assembly);

    cfg.AddOpenBehavior(
        typeof(ValidationBehavior<,>));
});


// ============================================================
// CORS
// ============================================================

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "Angular",
        policy =>
        {
            policy
                .WithOrigins(
                    "http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});


// ============================================================
// Build Application
// ============================================================

var app = builder.Build();
app.UseStaticFiles();

// ============================================================
// Middleware
// ============================================================

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseExceptionHandler();


// ============================================================
// Seed Identity Roles + Admin
// ============================================================

using (var scope = app.Services.CreateScope())
{
    var roleManager =
        scope.ServiceProvider
            .GetRequiredService<
                RoleManager<IdentityRole<Guid>>>();

    var userManager =
        scope.ServiceProvider
            .GetRequiredService<
                UserManager<ApplicationUser>>();

    await RoleSeeder.SeedAsync(
        roleManager);

    await AdminSeeder.SeedAsync(
        userManager,
        roleManager);
}


// ============================================================
// OpenAPI
// ============================================================

app.MapOpenApi();


// ============================================================
// Scalar
// ============================================================

app.MapScalarApiReference(options =>
{
    options
        .WithTitle("School Management API")
        .WithTheme(ScalarTheme.Default);
});


// ============================================================
// HTTP Request Pipeline
// ============================================================

app.UseHttpsRedirection();

app.UseCors("Angular");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();


// ============================================================
// Run
// ============================================================

app.Run();