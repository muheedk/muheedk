using OrderService.Services;
using Serilog;
using Serilog.Formatting.Compact;
using Shared.Kafka;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog for structured logging (Splunk-compatible JSON format)
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithEnvironmentName()
    .WriteTo.Console(new CompactJsonFormatter())
    .CreateLogger();

builder.Host.UseSerilog();

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Order Service API", Version = "v1" });
});

// Kafka Producer
builder.Services.AddKafkaProducer();

// Application services
builder.Services.AddScoped<IOrderService, OrderService.Services.OrderService>();

// Health checks
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

Log.Information("Order Service starting up");
app.Run();
