using Day06_AspNetCoreWebApi.Dtos;
using Day06_AspNetCoreWebApi.Interfaces;
using Day06_AspNetCoreWebApi.Middleware;
using Day06_AspNetCoreWebApi.Models;
using Day06_AspNetCoreWebApi.Repositories;
using Day06_AspNetCoreWebApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddSingleton<IRepository<int, Student>, InMemoryRepository<int, Student>>();
builder.Services.AddScoped<IStudentApiService, StudentApiService>();
builder.Services.AddTransient<IRequestAuditService, RequestAuditService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var service = scope.ServiceProvider.GetRequiredService<IStudentApiService>();
    await service.CreateAsync(new CreateStudentRequest(101, "Navidu", "Computer Engineering", 92, "navidu@univ.jfn.ac.lk"));
    await service.CreateAsync(new CreateStudentRequest(102, "Kamal", "Software Engineering", 76, null));
    await service.CreateAsync(new CreateStudentRequest(103, "Nimal", "Computer Engineering", 38, "nimal@example.com"));
    await service.CreateAsync(new CreateStudentRequest(104, "Kasuni", "Data Science", 64, null));
}

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("FrontendPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();
