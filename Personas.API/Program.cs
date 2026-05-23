using Microsoft.EntityFrameworkCore;
using Personas.API.Data;
using Personas.API.Middleware;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


var allowedOrigins = builder.Configuration["AllowedOrigins"] ?? "https://localhost:7200";
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();



app.UseCors("AngularPolicy");

// Middleware de API Key (antes de los controllers)
app.UseMiddleware<ApiKeyMiddleware>();

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();