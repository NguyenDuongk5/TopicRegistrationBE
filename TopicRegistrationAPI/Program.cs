using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using TopicRegistration.Repo.Base;
using TopicRegistrationRepo.Data;
using TopicRegistrationService.IService;
using TopicRegistrationRepo.Repo;
using TopicRegistrationService.Service;
using TopicRegistrationAPI.Services;

//var builder = WebApplication.CreateBuilder(args);
var options = new WebApplicationOptions
{
    Args = args,
    ContentRootPath = Directory.GetCurrentDirectory()
};

var builder = WebApplication.CreateBuilder(options);

// Tắt File Watcher trên Render
builder.Configuration.Sources.Clear();

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json",
                 optional: true,
                 reloadOnChange: false)
    .AddEnvironmentVariables();

// Database Configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));
builder.Services.AddHostedService<PeriodExpirationService>();

// Service Registrations
var services = new[] {
    // Services
    typeof(IUserService), typeof(UserService),
    typeof(ITopicService), typeof(TopicService),
    typeof(IAdminService), typeof(AdminService),
    typeof(ITopicPeriodService), typeof(TopicPeriodService),
    typeof(IMemberService), typeof(MemberService),
    typeof(IFeedbackService), typeof(FeedbackService),
    typeof(INotificationService), typeof(NotificationService),
    typeof(IDatabaseContext), typeof(DatabaseContext),
    typeof(IDashboardService), typeof(DashboardService),
    typeof(IPeriodService), typeof(PeriodService),
    typeof(IAttachmentService), typeof(AttachmentService),
    typeof(IGroupService), typeof(GroupService),
    
    // Repositories
    typeof(IUserRepo), typeof(UserRepo),
    typeof(ITopicRepo), typeof(TopicRepo),
    typeof(ITopicPeriodRepo), typeof(TopicPeriodRepo),
    typeof(IAttachmentRepo), typeof(AttachmentRepo)
    ,typeof(IGroupRepo), typeof(GroupRepo)
};

for (int i = 0; i < services.Length; i += 2)
{
    builder.Services.AddScoped(services[i], services[i+1]);
}

// Authentication Configuration
var key = Encoding.ASCII.GetBytes(builder.Configuration["JwtSettings:SecretKey"]);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

// Swagger Configuration
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Topic Registration API",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập theo định dạng: Bearer {token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

builder.Services.AddControllers();

var app = builder.Build();

// Middleware Pipeline
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();

//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint(
//            "/swagger/v1/swagger.json",
//            "Hệ thống quản lý đề tài v1"
//        );
//    });
//}
// Middleware Pipeline

app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "Hệ thống quản lý đề tài v1"
    );
});

if (!app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles(); // For file uploads/downloads
app.UseCors("AllowAll");
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        if (context.Response.HasStarted)
            throw;

        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new { message = ex.Message });
    }
});
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
