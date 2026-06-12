using AiReportingBackend.Api.Data;
using AiReportingBackend.Api.Services;
using Microsoft.EntityFrameworkCore;
using OpenAI.Chat;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<ReportingService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSingleton(
    new ChatClient(
        model: "gpt-4.1-mini",
        apiKey: builder.Configuration["OpenAI:ApiKey"]
    )
);
builder.Services.AddScoped<AiReportQueryService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AngularFrontend");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/health", () => Results.Ok("API is healthy"));

app.MapGet("/api/test-db", async (AppDbContext dbContext, CancellationToken cancellationToken) =>
{
    var customers = await dbContext.Customers
        .AsNoTracking()
        .OrderBy(customer => customer.CompanyName)
        .Take(10)
        .ToListAsync(cancellationToken);

    return Results.Ok(customers);
});

app.MapPost("/api/chat",
    async (ChatRequest request, AiReportQueryService reportQueryService, ReportingService reportingService) =>
    {
        var reportQuery = await reportQueryService.ParseAsync(request.Message);
        Console.WriteLine($"ReportType = {reportQuery.ReportType}");
        Console.WriteLine($"Visualization = {reportQuery.Visualization}");
        var response = reportingService.Execute(reportQuery);

        return response;
    });

app.Run();

record ChatRequest(string Message);
