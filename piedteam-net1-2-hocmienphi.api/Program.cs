using Microsoft.EntityFrameworkCore;
using piedteam_net1_2_hocmienphi.api.Extensions;
using piedteam_net1_2_hocmienphi.api.Middlewares;
using piedteam_net1_2_hocmienphi.repository;
using MailService = piedteam_net1_2_hocmienphi.service.Utils.Mail;
using MediaService = piedteam_net1_2_hocmienphi.service.Utils.MediaService;
using CloudinaryService = piedteam_net1_2_hocmienphi.service.Utils.CloudinaryService;

using AuthService = piedteam_net1_2_hocmienphi.service.AuthService;
using ProductService = piedteam_net1_2_hocmienphi.service.ProductService;

using piedteam_net1_2_hocmienphi.service.Utils.JwtService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddJwtServices(builder.Configuration);
builder.Services.AddSwaggerServices();

builder.Services.AddScoped<MailService.IService, MailService.Service>();
builder.Services.AddScoped<MediaService.IService, CloudinaryService.Service>();

builder.Services.AddScoped<AuthService.IService, AuthService.Service>();
builder.Services.AddScoped<ProductService.IService, ProductService.Service>();

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(nameof(JwtOptions)));

builder.Services.AddTransient<GlobalExceptionHandlerMiddleware>();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
if (app.Environment.IsDevelopment())
{
    // app.UseSwagger();
    // app.UseSwaggerUI();
    app.UseSwaggerApi();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
