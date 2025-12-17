using ApiGateway.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<FileStoringClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:FileStoring"] ?? "http://localhost:5088/");
});

builder.Services.AddHttpClient<FileAnalysisClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:FileAnalysis"] ?? "http://localhost:5099/");
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.MapControllers();

app.Run();
