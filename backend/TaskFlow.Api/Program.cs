using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<TaskFlowDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<TaskFlow.Api.Repositories.IUserRepository, TaskFlow.Api.Repositories.EfUserRepository>();
builder.Services.AddScoped<TaskFlow.Api.Repositories.ITaskRepository, TaskFlow.Api.Repositories.EfTaskRepository>();
builder.Services.AddScoped<TaskFlow.Api.Services.TaskService>();
builder.Services.AddScoped<TaskFlow.Api.Services.UserService>();
builder.Services.AddControllers();

// CORS Policy
var corsPolicyName = "FrontendDev";

builder.Services.AddCors(options =>
{
    options.AddPolicy(corsPolicyName, policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CORS include
app.UseCors(corsPolicyName);

// Use Middleware for error handling and exceptions
app.UseMiddleware<TaskFlow.Api.Common.ErrorHandlingMiddleware>();

// Map controllers
app.MapControllers();

app.Run();
