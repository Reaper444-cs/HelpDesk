using DotNetEnv;
using HelpDesk.API.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<HelpDeskDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DBCon") ?? throw new Exception("ConnectionString not found"));
});
// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

//DB


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
