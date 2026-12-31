using LinkEndpoints;
using url_shortener.database;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddValidation();


builder.Services.AddCors();
builder.Services.AddAuthentication()
    .AddJwtBearer("LocalAuthIssuer", Options =>
{
    Options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var authHeader = context.Request.Headers.Authorization.ToString();
            if (authHeader.StartsWith("LocalAuthIssuer ", StringComparison.OrdinalIgnoreCase))
            {
                context.Token = authHeader["LocalAuthIssuer ".Length..].Trim();
            }

            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("admin_greetings", policy => policy
        .RequireRole("admin")
        .RequireClaim("scope", "greetings_api"))

    .AddPolicy("user_routes", policy => policy.RequireRole("user").RequireClaim("scope", "user_endpoint"));

builder.Services.AddDbContextFactory<databaseContext>();
var app = builder.Build();

if (builder.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/", () => "Hello World!").RequireAuthorization("admin_greetings");
app.MapUrls();

app.Run();
