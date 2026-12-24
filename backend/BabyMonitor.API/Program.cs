using BabyMonitor.API.Common.Behaviors;
using BabyMonitor.API.Common.Exceptions;
using BabyMonitor.API.Data;
using BabyMonitor.API.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Unesite pristupni token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

builder.Services.AddAuthentication("Bearer")
    .AddBearerToken("Bearer");

builder.Services.AddAuthorization();
builder.Services.AddHealthChecks();

var connectionString = builder.Configuration.GetConnectionString("Main")
    ?? throw new InvalidOperationException("Nedostaje connection string Main.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<IAppDbContext>(sp =>
    sp.GetRequiredService<AppDbContext>());

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<Program>();
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
    cfg.AddOpenBehavior(typeof(WriteBehavior<,>));
});

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddSingleton<WriteGate>();
builder.Services.AddScoped<AutomationService>();
builder.Services.AddScoped<DeviceCommandService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(
            "https://iot-babymonitorproject-production.up.railway.app"
        )
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Configuration.GetValue<bool>("Database:MigrateOnly"))
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await db.Database.MigrateAsync();

    var migrations = await db.Database.GetAppliedMigrationsAsync();

    Console.WriteLine($"Broj primijenjenih migracija: {migrations.Count()}");

    return;
}

app.UseExceptionHandler();

app.UseRouting();

app.UseCors("FrontendPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health").AllowAnonymous();

if (app.Environment.IsDevelopment() ||
    app.Configuration.GetValue<bool>("EnableSwagger"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (app.Environment.IsDevelopment())
{
    app.MapControllers();
}
else
{
    app.MapControllers().RequireAuthorization();
}

app.Run();