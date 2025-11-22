using ProHub.API.ExceptionHandling;
using ProHub.Application.Commands;
using ProHub.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler("/error");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Map("/error", (HttpContext context, IHostEnvironment env, ILogger<Program> logger) =>
{
    // Obtain the exception caught by the middleware
    var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
    
    // ex is the original thrown exception
    var ex = exceptionHandlerPathFeature?.Error;

    if (ex != null)
    {
        logger.LogError(ex, "Exception caught: {Path}", exceptionHandlerPathFeature?.Path);
    }

    return ExceptionHandler.HandleException(ex!, context, env);
}).ExcludeFromDescription();

app.Run();
