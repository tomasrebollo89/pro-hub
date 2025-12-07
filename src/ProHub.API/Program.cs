using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ProHub.API.ExceptionHandling;
using ProHub.Application.Commands;
using ProHub.Application.Queries;
using ProHub.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddApplicationQueries();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();

// Add JWT Authentication
var jwtSection = builder.Configuration.GetSection("Jwt");
var key = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key not configured");
var issuer = jwtSection["Issuer"] ?? "ProHub";
var audience = jwtSection["Audience"] ?? "ProHubClients";

var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        // Validate that the token exists in the token store (e.g. not revoked)
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                try
                {
                    var tokenStore = context.HttpContext.RequestServices.GetService(typeof(ProHub.Domain.Interfaces.Authentication.ITokenStore)) as ProHub.Domain.Interfaces.Authentication.ITokenStore;
                    if (tokenStore == null)
                    {
                        // No token store configured; allow but log
                        return;
                    }

                    var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
                    string token = null;
                    if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                    {
                        token = authHeader.Substring("Bearer ".Length).Trim();
                    }

                    if (string.IsNullOrEmpty(token))
                    {
                        context.Fail("Missing token");
                        return;
                    }

                    var isActive = await tokenStore.IsTokenActiveAsync(token);
                    if (!isActive)
                    {
                        context.Fail("Token is not active or has been revoked");
                    }
                }
                catch (Exception ex)
                {
                    context.Fail("Token validation error");
                }
            }
        };
    });

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ProHub API", Version = "v1" });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter JWT token in the format: Bearer {token}",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };

    c.AddSecurityDefinition("Bearer", securityScheme);

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() }
    });
});

var app = builder.Build();

app.UseExceptionHandler("/error");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Add authentication middleware
app.UseAuthentication();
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
