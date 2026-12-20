using BookTracker.API.Middleware;
using BookTracker.Application.Interfaces;
using BookTracker.Application.Services;
using BookTracker.Infrastructure.AI;
using BookTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IRecommendationService, RecommendationService>();

var geminiOptions = new GeminiOptions
{
    ApiKey = builder.Configuration["AI:ApiKey"] ?? string.Empty,
    BaseUrl = builder.Configuration["AI:BaseUrl"] ?? "https://generativelanguage.googleapis.com/v1beta",
    Model = builder.Configuration["AI:Model"] ?? "gemini-3.5-flash-lite",
    EmbeddingModel = builder.Configuration["AI:EmbeddingModel"] ?? "gemini-embedding-2",
    EmbeddingDimensions = int.TryParse(builder.Configuration["AI:EmbeddingDimensions"], out var dimensions)
        ? dimensions
        : 768
};
builder.Services.AddSingleton(geminiOptions);
builder.Services.AddHttpClient<IAIService, GeminiAiService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.MigrateAsync();
    }
}

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();
