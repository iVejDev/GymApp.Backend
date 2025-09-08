using Microsoft.EntityFrameworkCore;
using GymApp.Backend.Data;
using GymApp.Backend.Repositories;
using GymApp.Backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Lägg till tjänster till DI-containern
builder.Services.AddControllers();

// Konfigurera Entity Framework med SQLite
builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrera alla Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITrainingSessionRepository, TrainingSessionRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();

// Registrera alla Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITrainingSessionService, TrainingSessionService>();
builder.Services.AddScoped<IBookingService, BookingService>();

// Swagger för API-dokumentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "GymApp API", 
        Version = "v1",
        Description = "REST API för GymApp - komplett system för gym-hantering"
    });
});

// CORS för frontend-anslutning (React kommer köra på port 3000)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:3001") // Flera portar för säkerhets skull
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // För framtida authentication
    });
});

var app = builder.Build();

// Konfigurera HTTP-pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "GymApp API v1");
        c.RoutePrefix = "swagger";
        c.DocumentTitle = "GymApp API Documentation";
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");
app.UseAuthorization();
app.MapControllers();

// Lägg till en enkel health check
app.MapGet("/health", () => Results.Ok(new { 
    status = "healthy", 
    timestamp = DateTime.UtcNow,
    message = "GymApp Backend is running!" 
}));

app.Run();