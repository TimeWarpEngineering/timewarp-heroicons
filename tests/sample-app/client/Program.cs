#region Purpose
// Start the Blazor WebAssembly sample that displays the icon components.
#endregion

namespace sample_app;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

public class Program
{
    public static async Task Main(string[] args)
    {
        var webAssemblyHostBuilder = WebAssemblyHostBuilder.CreateDefault(args);
        webAssemblyHostBuilder.RootComponents.Add<App>("#app");
        webAssemblyHostBuilder.RootComponents.Add<HeadOutlet>("head::after");

        webAssemblyHostBuilder.Services.AddScoped(serviceProvider => new HttpClient { BaseAddress = new Uri(webAssemblyHostBuilder.HostEnvironment.BaseAddress) });

        await webAssemblyHostBuilder.Build().RunAsync();
    }
}
