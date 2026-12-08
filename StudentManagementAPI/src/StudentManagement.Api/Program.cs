using StudentManagement.Application;
using StudentManagement.Application.Options;
using StudentManagement.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<AcademicSettings>(
    builder.Configuration.GetSection(AcademicSettings.SectionName));

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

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
