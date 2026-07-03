using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Services;
using FuenteSodasKioskoWpf.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Markup;

namespace FuenteSodasKioskoWpf;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        AppDomain.CurrentDomain.UnhandledException += (s, ex) =>
        {
            File.WriteAllText("crash_log.txt", ex.ExceptionObject.ToString());
        };

        DispatcherUnhandledException += (s, ex) =>
        {
            File.WriteAllText("crash_log.txt", ex.Exception.ToString());
            ex.Handled = true;
        };


        base.OnStartup(e);

        // Cultura: pesos mexicanos en formatos de moneda.
        var ci = new CultureInfo("es-MX");
        CultureInfo.DefaultThreadCurrentCulture = ci;
        CultureInfo.DefaultThreadCurrentUICulture = ci;
        Thread.CurrentThread.CurrentCulture = ci;
        Thread.CurrentThread.CurrentUICulture = ci;
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(ci.IetfLanguageTag)));

        // Manejadores globales de excepciones (registran y muestran el error).
        AppLog.RegistrarManejadoresGlobales();
        DispatcherUnhandledException += (s, args) =>
        {
            AppLog.Registrar("DispatcherUnhandledException", args.Exception);
            AppLog.MostrarEnPantalla(args.Exception);
            args.Handled = true; // evita el cierre abrupto
        };

        // Inyección de dependencias.
        var sc = new ServiceCollection();
        ConfigureServices(sc);
        Services = sc.BuildServiceProvider();

        var window = Services.GetRequiredService<MainWindow>();
        Services.GetRequiredService<PosCartSyncService>();

        window.Show();
    }

    private static void ConfigureServices(IServiceCollection s)
    {
        // ---- Configuración (appsettings.json) ----
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        // ---- Origen de datos ----
        // UsarBaseDatos = true  -> SQL Server (SqlMenuRepository)
        // UsarBaseDatos = false -> JSON local (JsonMenuRepository, respaldo)
        bool usarBd = bool.TryParse(config["UsarBaseDatos"], out var b) && b;
        if (usarBd)
        {
            //string cs = config.GetConnectionString("FuenteSodas") ?? string.Empty;
            string cs = config.GetConnectionString("FuenteSodasCasaLey") ?? string.Empty;
            s.AddSingleton<IMenuRepository>(_ => new SqlMenuRepository(cs));
            s.AddSingleton<ImageService>(_ => new ImageService(cs));
        }

        s.AddSingleton<CartService>();
        s.AddSingleton<KioskService>();
        s.AddSingleton<NavigationService>();
        s.AddSingleton<BackgroundService>();
        s.AddSingleton<IConfiguration>(config);
        s.AddSingleton<ITicketPrinterService, TicketPrinterStub>();
        s.AddSingleton<IXMLService, XMLService>();
        s.AddSingleton<PosCartSyncService>();

        // ---- Ventana y ViewModels ----
        s.AddSingleton<MainViewModel>();
        s.AddSingleton<MainWindow>();
        s.AddTransient<WelcomeViewModel>();
        s.AddTransient<MenuViewModel>();
        s.AddTransient<CustomizeViewModel>();
        s.AddTransient<CartViewModel>();
        s.AddTransient<PayViewModel>();
        s.AddTransient<CallbackViewModel>();
    }
}
