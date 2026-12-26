using System.Reflection;
using System.Text.Json.Serialization;
using Contoso.Logistics.Billing.Api.Application;
using Contoso.Logistics.Billing.Api.Infrastructure;
using Contoso.Logistics.Billing.Api.Infrastructure.Clients;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// data
builder.Services.AddDbContext<BillingDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BillingDb")));

// application services
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddOptions<BillingOptions>()
    .Bind(builder.Configuration.GetSection(BillingOptions.Section))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddScoped<InvoiceService>();
builder.Services.AddScoped<RateCardService>();

// other modules
builder.Services.AddHttpClient<ShipmentsClient>(client =>
        client.BaseAddress = new Uri(builder.Configuration["Modules:Shipments:BaseUrl"]
                                     ?? throw new InvalidOperationException("Modules:Shipments:BaseUrl is not configured.")))
    .AddStandardResilienceHandler();

// web api
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Contoso Logistics - Billing API", Version = "v1" });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"));
});
builder.Services.AddHealthChecks().AddDbContextCheck<BillingDbContext>();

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
