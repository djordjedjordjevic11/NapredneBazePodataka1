
using NapredneBazePodataka1.Repo;
using StackExchange.Redis;
using NapredneBazePodataka1.Services;
using Microsoft.OpenApi.Models;
using NapredneBazePodataka1.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Redis konekcija
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();

    return ConnectionMultiplexer.Connect(
        config["Redis:ConnectionString"]!);
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Controllers
builder.Services.AddControllers();

// SignalR
builder.Services.AddSignalR();

// Repositories
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<SessionRepository>();
builder.Services.AddScoped<GameRepository>();
builder.Services.AddScoped<PlayerAnswerRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<GameRoundRepository>();
builder.Services.AddScoped<ScoringRepository>();

// Services
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<GameService>();
builder.Services.AddScoped<PlayerAnswerService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<GameRoundService>();
builder.Services.AddScoped<ScoringService>();

// Background service
builder.Services.AddHostedService<RoundBackgroundService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "NapredneBazePodataka1",
        Version = "1.0"
    });
});

var app = builder.Build();

// Middleware
app.UseRouting();

app.UseCors("AngularPolicy");

app.UseHttpsRedirection();

app.UseAuthorization();

// Endpoints
app.MapControllers();

app.MapHub<GameHub>("/gameHub");

// Swagger
app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "NapredneBazePodataka1 API v1"
    );

    c.ConfigObject.AdditionalItems["validatorUrl"] = "none";
});

// Pocetna ruta - Swagger
app.MapGet("/", async context =>
{
    context.Response.Redirect("/swagger");
    await Task.CompletedTask;
});

app.Run();
