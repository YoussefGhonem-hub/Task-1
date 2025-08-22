// Program.cs
using ExamService.Application.Abstractions;
using ExamService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// ── Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Exam Service",
        Version = "v1",
        Description = "Microservice that handles core exam logic: create, retrieve, start, submit & score."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }
});

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseInMemoryDatabase("ExamServiceDb"));

builder.Services.AddScoped<IExamRepository, ExamRepository>();
builder.Services.AddScoped<IExamSessionRepository, ExamSessionRepository>();
builder.Services.AddScoped<IExamService, ExamService.Application.Services.ExamService>();

builder.Services.AddHealthChecks();

var app = builder.Build();


var enableSwagger = builder.Configuration.GetValue<bool>(
    "Swagger:Enabled"
);

if (enableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI(opt =>
    {
        opt.SwaggerEndpoint("/swagger/v1/swagger.json", "Exam Service v1");
        opt.RoutePrefix = "swagger"; // UI served at /swagger (index.html auto-resolves)
    });

    // Redirect root to Swagger UI
    app.MapGet("/", () => Results.Redirect("/swagger/index.html"));
}


app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
