using System.Reflection;

namespace CacaMantos.Admin.API.Common.Endpoints
{
    public static class EndpointExtensions
    {
        public static IServiceCollection AddApiEndpoints(this IServiceCollection services, Assembly assembly)
        {
            IEnumerable<Type> endpointTypes = assembly.GetTypes()
                .Where(t => t is { IsAbstract: false, IsInterface: false } && typeof(IApiEndpoint).IsAssignableFrom(t));

            foreach (Type endpointType in endpointTypes)
                services.AddSingleton(typeof(IApiEndpoint), endpointType);

            return services;
        }

        public static WebApplication MapApiEndpoints(this WebApplication app)
        {
            foreach (IApiEndpoint endpoint in app.Services.GetServices<IApiEndpoint>())
                endpoint.MapEndpoints(app);

            return app;
        }

        public static IServiceCollection RegisterApiEndpointsFromAssemblyContaining<T>(this IServiceCollection services)
        {
            return services.AddApiEndpoints(typeof(T).Assembly);
        }
    }
}
