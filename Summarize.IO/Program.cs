using Microsoft.Win32;
using Scalar.AspNetCore;
using Summarize.IO.Interfaces;
using Summarize.IO.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register services to the container - One service instance / request
builder.Services.AddControllers();

// Register the Typed HttpClient for SummarizerService
//builder.Services.AddScoped<ISummarizer, SummarizerService>();
builder.Services.AddHttpClient<ISummarizer, SummarizerService>(client =>
{
    //Pointing to the local Ollama daemon
    client.BaseAddress = new Uri("http://localhost:11434/");

    // Giving LLM enough time to think
    client.Timeout = TimeSpan.FromMinutes(3);
});





var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
