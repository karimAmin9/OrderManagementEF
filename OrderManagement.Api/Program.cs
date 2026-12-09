using System.Text.Json.Serialization;
using System.Text.Json;
using Mediator;
using OrderManagement.Api.Util;
using WorkLog.Api.Util;
using OrderManagement.Dal;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

ConfigureServices(builder.Services, builder.Configuration, builder.Environment);

WebApplication app = builder.Build();

ConfigureMiddleware(app, app.Environment);
ConfigureEndpoints(app);

app.Run();

//
// Add services to the container.
//
void ConfigureServices(IServiceCollection services, IConfiguration configuration, IHostEnvironment env)
{
  services.AddControllers();
  services.AddEndpointsApiExplorer();

  services.AddRouting(options => options.LowercaseUrls = true);

  services.AddControllers(options => options.ReturnHttpNotAcceptable = true)
					.AddJsonOptions(options =>
					{
						options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
						options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
						options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
					});

	services.AddOpenApiDocument(settings =>
    settings.PostProcess = doc => doc.Info.Title = "Work Hour Logging API");

  services.AddCors(builder =>
    builder.AddDefaultPolicy(policy =>
      policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()));

  //
  // TODO: Add OrderManagementContext
  //
  var connectionString = configuration.GetConnectionString("OrderDbConnection");
  services.AddDbContext<OrderManagementContext>(options => options.UseSqlServer(connectionString).EnableSensitiveDataLogging());

    //
    // TODO: Add TransactionCommandBehavior
    //

    services.AddMediator().AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionCommandBehavior<,>));


    if (env.IsDevelopment())
  {
    services.AddHostedService<DbInitializer>();
  }
}

//
// Configure the HTTP request pipeline.
//
void ConfigureMiddleware(IApplicationBuilder app, IHostEnvironment env)
{
  if (env.IsDevelopment())
  {
    app.UseOpenApi();
    app.UseSwaggerUi();
  }

  app.UseHttpsRedirection();
  app.UseAuthorization();
}

void ConfigureEndpoints(IEndpointRouteBuilder app)
{
  app.MapControllers();
}
