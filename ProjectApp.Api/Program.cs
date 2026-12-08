using Microsoft.EntityFrameworkCore;
using ProjectApp.Api.Data;
using ProjectApp.Api.Handler;
using ProjectApp.Api.Interfaces.Repositories;
using ProjectApp.Api.Interfaces.Services;
using ProjectApp.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails( options =>
{
    options.CustomizeProblemDetails = ctx =>
    {
        ctx.ProblemDetails.Extensions.TryAdd("traceId",ctx.HttpContext.TraceIdentifier);
        ctx.ProblemDetails.Extensions["timeStamp"] = DateTime.UtcNow;
        ctx.ProblemDetails.Instance = $"{ctx.HttpContext.Request.Method} {ctx.HttpContext.Request.Path}";
    };
});

builder.Services.AddCors( options=>
{
    options.AddPolicy("ATS", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddHealthChecks();
    
builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyCustomConnection")));

builder.Services.AddScoped<ICompanyJobService, CompanyJobService>();

builder.Services.AddScoped<ICompanyJobRepository, CompanyJobRepository>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(u =>
    {
        u.DisplayRequestDuration();
        u.EnableValidator(null);
    });
}

app.UseCors("ATS");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


