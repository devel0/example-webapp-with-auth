using ExampleWebApp.Backend.WebApi.Services.Fake;

var cts = new CancellationTokenSource();

var builder = WebApplication.CreateBuilder(args);

// setup logger
builder.SetupLogger();

// load config from appsettings, environment and user-secrets
builder.Configuration.SetupAppSettings(builder.Environment.EnvironmentName);

// configure database connection string and provider
builder.ConfigureDatabase();

// compress response
builder.SetupCompression();

// customize cookie name and Secure, HttpOnly, SameSite strict options
builder.SetupApplicationCookie();

// add Identity provider with custom ApplicationUser and system IdentityRole role management
builder.Services.SetupIdentityProvider();

string? corsAllowedOrigins = null;

// add cors, in development environment, for given corsAllowedOrigins
builder.SetupSecurityPolicies(corsAllowedOrigins);

// add JWT bearer authentication with handling of failed authentication to resume within refresh token
builder.SetupJWTAuthentication();

// Add services to the container.
builder.Services.AddScoped(typeof(CancellationToken), sp => cts.Token);
builder.Services.AddScoped<IJWTService, JWTService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUtilService, UtilService>();
builder.Services.AddScoped<IFakeService, FakeService>();
builder.Services.AddScoped<IWebSocketService<ExampleWSProtocol>, ExampleWebSocketService>();
builder.Services.AddScoped<ServerMemoryService>();

// Add hosted services.
builder.Services.AddHostedService<WorkerMainService>();

// setup default roles admin, user, advanced
builder.Services.SetupRoles();

// setup proxy for forward headers
var cfg = builder.Configuration.GetAppConfig();
if (cfg.Server.ProxyIp is not null)
{
    builder.SetupProxy(cfg.Server.ProxyIp);
}

// add controllers
builder.SetupControllers();

builder.Services.AddProblemDetails();

// setup json serialization behaviors
builder.Services.SetupJson();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGenCustom();

// setup client static files serving on production
builder.SetupSpa();

//----------------------------------------------------------------------------------
// APP BUILD
//----------------------------------------------------------------------------------

var app = builder.Build();

// performs appsettings configuration sanity checks
app.Configuration.SanityCheck();

// use response compression
app.SetupCompression();

// connects host application lifetime started, stopping, stopped magaging cancellation of given token source
app.SetupLifetime(cts);

// custommize exception handling
app.SetupException();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
    app.ConfigSwagger();

if (corsAllowedOrigins is not null)
{
    app.UseCors(APP_CORS_POLICY_NAME);
}

if (app.Environment.IsProduction())
    app.UseHttpsRedirection();

// adds authentication middleware
app.UseAuthentication();

// add websocket support
app.UseWebSockets(new WebSocketOptions
{
    KeepAliveInterval = WS_KEEPALIVE_INTERVAL
});

// adds routing middleware
app.UseRouting();

// adds authorization middleware
app.UseAuthorization();

// asp net core minimal apis configuration
app.ConfigApis();

if (cfg.Server.ProxyIp is not null)
{
    // enable parsing of X-Real-IP from proxy
    app.UseForwardedHeaders();
}

// add endpoints controller related
app.MapControllers(); 

// auto apply database pending migrations
await app.ApplyDatabaseMigrations(cts.Token);

// seed database admin user and roles
await app.InitializeDatabaseAsync(cts.Token);

// setup mapping for serving spa static files
app.MapSpaStaticFiles();

//----------------------------------------------------------------------------------
// APP START
//----------------------------------------------------------------------------------

// start app
await app.StartAsync();

if (!app.Configuration.IsUnitTest())
{
    app.Logger.LogInformation($"Environment: {app.Environment.EnvironmentName}");

    app.Logger.LogInformation($"Listening on {string.Join(" ", app.Urls.Select(w => w.ToString()))}");
}

// wait for app graceful shutdown
await app.WaitForShutdownAsync();

// app run
app.Run();

// follow is for unit testing
public partial class Program { }