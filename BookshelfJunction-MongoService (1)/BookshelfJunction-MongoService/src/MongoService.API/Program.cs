using MassTransit;
using MongoService.Application.Interfaces;
using MongoService.Infrastructure.Consumers;
using MongoService.Infrastructure.Persistence;
using MongoService.Infrastructure.Repositories;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/mongoservice-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();

// MongoDB
builder.Services.AddSingleton<MongoDbContext>();
builder.Services.AddScoped<IBookDocumentRepository, BookDocumentRepository>();

// MassTransit – RabbitMQ Consumers
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<BookCreatedEventConsumer>();
    x.AddConsumer<BookUpdatedEventConsumer>();
    x.AddConsumer<BookDeletedEventConsumer>();
    x.AddConsumer<BookPriceUpdatedEventConsumer>();

    x.SetKebabCaseEndpointNameFormatter();

    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMQ:Host"], "/", h =>
        {
            h.Username(builder.Configuration["RabbitMQ:Username"]!);
            h.Password(builder.Configuration["RabbitMQ:Password"]!);
        });
        cfg.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
        cfg.ConfigureEndpoints(ctx);
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "BookshelfJunction MongoService API", 
        Version = "v1",
        Description = "Read-only MongoDB replica API for querying synced books"
    });
});

// CORS for Angular
builder.Services.AddCors(options =>
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MongoService v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseSerilogRequestLogging();
app.UseCors("AllowAngular");
app.MapControllers();

// Health endpoint
app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    service = "MongoService",
    description = "MongoDB event consumer + read API",
    time = DateTime.UtcNow
}))
.WithName("HealthCheck");

// Root redirect to Swagger
app.MapGet("/", () => Results.Redirect("/swagger"))
   .ExcludeFromDescription();

Log.Information("MongoService starting...");
Log.Information("Swagger UI: http://localhost:5001/swagger");
Log.Information("Health Check: http://localhost:5001/health");
Log.Information("Books API: http://localhost:5001/api/books");

app.Run();
