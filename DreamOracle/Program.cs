using DreamOracle.Application;
using DreamOracle.Domain.Interfaces;
using DreamOracle.Infrastructure;
using DreamOracle.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddEnvironmentVariables();


var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");




builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddApplication(); 
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IOpenAIService>(provider =>
{
    var httpClient = provider.GetRequiredService<HttpClient>();
    return new GeminiService(apiKey, httpClient);
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();