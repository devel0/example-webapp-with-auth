namespace ExampleWebApp.Backend.WebApi;

public static partial class Extensions
{

    public static void SetupProxy(this WebApplicationBuilder builder, string proxyIp)
    {
        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.ForwardedForHeaderName = "X-Real-IP";

            options.KnownProxies.Add(IPAddress.Parse(proxyIp));
        });        
    }

}