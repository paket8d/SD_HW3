using FileAnalysisService.Persistence;
using FileAnalysisService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IPlagiarismAnalyzer, PlagiarismAnalyzer>();
builder.Services.AddHttpClient<ISubmissionFileClient, SubmissionFileClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:FileStore"] ?? "http://localhost:5088/");
});

builder.Services.AddHttpClient<IWordCloudClient, WordCloudClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:WordCloud"] ?? "https://quickchart.io/");
});
builder.Services.AddScoped<IAnalysisService, AnalysisService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

app.UseRouting();
app.MapControllers();

app.Run();
