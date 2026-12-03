using Day07.Application;
using Day07.Application.Options;
using Day07.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// 1. Options Pattern Binding
builder.Services.Configure<AcademicSettings>(
    builder.Configuration.GetSection(AcademicSettings.SectionName));

// 2. Clean Layered DI Registration
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
