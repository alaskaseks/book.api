using System.Globalization;
using System.Reflection;
using System.Text;
using DotNetEnv;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using BookingApi.Api.Middleware;
using BookingApi.Api.Models;
using BookingApi.Application.Mappings;
using BookingApi.Application.Options;
using BookingApi.Application.Services.Auth;
using BookingApi.Application.Services.Bookings;
using BookingApi.Application.Services.Categories;
using BookingApi.Application.Services.Email;
using BookingApi.Application.Services.Hash;
using BookingApi.Application.Services.Resources;
using BookingApi.Application.Services.Token;
using BookingApi.Application.Validators;
using BookingApi.Domain.Interfaces;
using BookingApi.Infrastructure.Data;
using BookingApi.Infrastructure.Options;
using BookingApi.Infrastructure.Repositories;
using BookingApi.Infrastructure.Services.Email;
using BookingApi.Infrastructure.Services.Hash;
using BookingApi.Infrastructure.Services.Token;
using Serilog;

namespace BookingApi.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            if (File.Exists(".env"))
            {
                Env.Load();
            }
            var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", true).Build();

            Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

            try
            {
                Log.Information("Running web-application");
                var builder = WebApplication.CreateBuilder(args);
                ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("en");

                builder.Host.UseSerilog();

                builder.Services.AddOptions<JwtOptions>()
                .BindConfiguration(JwtOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

                builder.Services.AddOptions<GmailOptions>()
                .BindConfiguration(GmailOptions.SectionName);

                builder.Services.AddOptions<AppOptions>()
                .BindConfiguration(AppOptions.SectionName);

                #region services

                builder.Services.AddScoped<IUserRepository, UserRepository>();
                builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
                builder.Services.AddScoped<IResourceRepository, ResourceRepository>();
                builder.Services.AddScoped<IBookingRepository, BookingRepository>();

                builder.Services.AddSingleton<IPasswordService, PasswordService>();
                builder.Services.AddScoped<IEmailService, GmailService>();
                builder.Services.AddScoped<ITokenService, JwtTokenService>();

                builder.Services.AddScoped<IAuthService, AuthService>();
                builder.Services.AddScoped<ICategoryService, CategoryService>();
                builder.Services.AddScoped<IResourceService, ResourceService>();
                builder.Services.AddScoped<IBookingService, BookingService>();
                #endregion

                builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

                builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

                builder.Services.AddControllers(options => options.Filters.Add<ValidationFilter>())
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = context => new ObjectResult(
                        new ResponseModel<object>
                        {
                            StatusCode = StatusCodes.Status400BadRequest,
                            Message = "Invalid request data"
                        })
                    {
                        StatusCode = StatusCodes.Status400BadRequest
                    };
                });

                builder.Services.AddEndpointsApiExplorer();

                builder.Services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
                    {
                        Title = "Booking WebAPI",
                        Version = "v1.0",
                        Description = "Documentation for Booking REST API on ASP.Net Core"
                    });
                    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
                    if (File.Exists(xmlPath))
                    {
                        c.IncludeXmlComments(xmlPath);
                    }
                    c.EnableAnnotations();

                    c.AddSecurityDefinition("Bearer" , new OpenApiSecurityScheme
                    {
                        Name="Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "Bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "Enter JWT-token(Do not use prefix Bearer)"
                    });

                    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                    });
                });

                var connectionString = builder.Configuration.GetConnectionString("SqliteConnection");
                if (connectionString == null)
                {
                    throw new Exception("No connection string. Please provide in appsettings.json");
                }
                builder.Services.AddDbContext<DataContext>(options => options.UseSqlite(connectionString));

                #region jwt config
                var jwtOptions = builder.Configuration
                .GetSection(JwtOptions.SectionName)
                .Get<JwtOptions>() ?? new JwtOptions();

                builder.Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtOptions.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwtOptions.Audience,

                        ValidateLifetime = true,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(Encoding
                                .UTF8
                                .GetBytes(jwtOptions.Key)),
                        ValidateIssuerSigningKey = true,

                        ClockSkew = TimeSpan.Zero,

                        RoleClaimType = "role",
                        NameClaimType = "email"
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = async context =>
                        {
                            context.HandleResponse();
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            context.Response.ContentType = "application/json";

                            await context.Response.WriteAsJsonAsync(new ResponseModel<object>
                            {
                                StatusCode = 401,
                                Message = context.AuthenticateFailure?.Message ?? "Required valid Bearer token"
                            });
                        },
                        OnForbidden = async context =>
                        {
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                            context.Response.ContentType = "application/json";

                            await context.Response.WriteAsJsonAsync(new ResponseModel<object>
                            {
                                StatusCode = 403,
                                Message = "Access denied"
                            });
                        }
                    };
                });

                builder.Services.AddAuthorization();
                #endregion

                var app = builder.Build();

                using (var scope = app.Services.CreateScope())
                {
                    await DbSeeder.SeedAsync(scope.ServiceProvider, builder.Configuration);
                }

                app.UseSerilogRequestLogging();

                app.UseMiddleware<ExceptionMiddleware>();

                app.UseSwagger();
                app.UseSwaggerUI();
                app.MapGet("/", () => Results.Redirect("/swagger"));

                app.UseAuthentication();
                app.UseAuthorization();

                app.MapControllers();

                await app.RunAsync();

            }
            catch (Exception ex) when (ex is not HostAbortedException)
            {
                Console.WriteLine($"REAL ERROR: {ex.InnerException?.Message ?? ex.Message}");
                Log.Fatal(ex, "Application stopped with fatal error");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

    }
}
