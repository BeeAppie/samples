using Uno.UI.Hosting;

namespace BeeAppieSampleUno;

public static class Program
{
    public static void Main(string[] args)
    {
        var host = UnoPlatformHostBuilder.Create()
            .App(() => new App())
            .UseAppleUIKit()
            .Build();
        host.Run();
    }
}
