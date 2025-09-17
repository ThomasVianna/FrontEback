var builder = WebApplication.CreateBuilder(args);

// Adiciona CORS antes de construir o app
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5501/hello") // porta do seu HTML
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors(); // Use CORS antes dos controllers
app.UseAuthorization();
app.MapControllers();

app.Run();
