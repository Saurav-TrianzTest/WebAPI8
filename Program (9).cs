using System.Reflection;
using System.Text.Json.Serialization;
using Contoso.Logistics.Shipments.Api.Application;
using Contoso.Logistics.Shipments.Api.Infrastructure;
using Contoso.Logistics.Shipments.Api.Infrastructure.Clients;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// data
builder.Services.AddDbContext<ShipmentsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ShipmentsDb")));

// application services
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ShipmentService>();

// other modules
builder.Services.AddHttpClient<FleetClient>(client =>
        client.BaseAddress = new Uri(builder.Configuration["Modules:Fleet:BaseUrl"]
                                     ?? throw new InvalidOperationException("Modules:Fleet:BaseUrl is not configured.")))
    .AddStandardResilienceHandler();

// web api
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Contoso Logistics - Shipments API", Version = "v1" });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"));
});
builder.Services.AddHealthChecks().AddDbContextCheck<ShipmentsDbContext>();

var app = builder.Build();

app.UseExceptionHandler(new ExceptionHandlerOptions { SuppressDiagnosticsCallback = context => false });
app.UseStatusCodePages();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
