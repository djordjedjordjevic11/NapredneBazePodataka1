
using NapredneBazePodataka1.Repo;
using StackExchange.Redis;
using NapredneBazePodataka1.Services;
using Microsoft.OpenApi.Models;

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
    options.AddPolicy("CORS", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
              .WithOrigins(
                  "http://localhost:5173",
                  "https://localhost:5173",
                  "http://127.0.0.1:5173",
                  "https://127.0.0.1:5173"
              );
    });
});

// Controllers
builder.Services.AddControllers();

builder.Services.AddScoped<UserRepository>();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<SessionRepository>();
builder.Services.AddScoped<GameService>();
builder.Services.AddScoped<GameRepository>();
builder.Services.AddScoped<PlayerAnswerRepository>();
builder.Services.AddScoped<PlayerAnswerService>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<GameRoundRepository>();
builder.Services.AddScoped<GameRoundService>();
builder.Services.AddScoped<ScoringRepository>();
builder.Services.AddScoped<ScoringService>();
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
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
var app = builder.Build();

app.UseCors("AngularPolicy");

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

app.UseRouting();

app.UseCors("CORS");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Pocetna ruta - Swagger
app.MapGet("/", async context =>
{
    context.Response.Redirect("/swagger");
    await Task.CompletedTask;
});

app.Run();
