using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Interfaces.Images;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using FuenteSodasKioskoWpf.Services.Images;
using FuenteSodasKioskoWpf.ViewModels;
using FuenteSodasKioskoWpf.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;

namespace FuenteSodasKioskoWpf;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;
    private FocusGuardService? _focusGuard;
    private static void AplicarTema(Marca marca)
    {
        Application.Current.Resources["PrimarioBrush"] = CrearBrush(marca.ColorPrimario);
        Application.Current.Resources["PrimarioOscuroBrush"] = CrearBrush(marca.ColorPrimarioOscuro);
        Application.Current.Resources["ColorMedio"] = CrearBrush(marca.ColorMedio);
        Application.Current.Resources["ColorLight"] = CrearBrush(marca.ColorLight);
        Application.Current.Resources["ColorBotonRegresar"] = CrearBrush(marca.ColorBotonRegresar);
        Application.Current.Resources["AcentoBrush"] = CrearBrush(marca.ColorAcento);
        Application.Current.Resources["FondoBrush"] = CrearBrush(marca.ColorFondo);
        Application.Current.Resources["TextoSobrePrimarioBrush"] = CrearBrush(marca.ColorTextoSobrePrimario);
    }

    private static SolidColorBrush CrearBrush(string hex)
    {
        var color = (Color)ColorConverter.ConvertFromString(hex);
        var brush = new SolidColorBrush(color);
        brush.Freeze(); // inmutable: mejor performance, ya no cambia hasta reiniciar la app
        return brush;
    }
    protected override async void OnStartup(StartupEventArgs e)
    {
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

        //_focusGuard = new FocusGuardService();
        //_focusGuard.Iniciar();

        // Inyección de dependencias.
        var sc = new ServiceCollection();
        ConfigureServices(sc);
        Services = sc.BuildServiceProvider();

        // Primer arranque: si no hay config de marca, mostrar asistente en vez del kiosco.
        //var configService = Services.GetRequiredService<IThemeConfigService>();
        //if (!configService.ExisteConfiguracion())
        //{
        //    var setupWindow = Services.GetRequiredService<SetupWindow>();
        //    setupWindow.Show();
        //    return;
        //}

        var marcaProvider = Services.GetRequiredService<IThemeProvider>();
        await marcaProvider.InicializarAsync();
        AplicarTema(marcaProvider.Theme);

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
            string cs = config.GetConnectionString("FuenteSodasCasaLey") ?? string.Empty;
            s.AddSingleton<IMenuRepository>(_ => new SqlMenuRepository(cs));
            s.AddSingleton<ImageService>(_ => new ImageService(cs));
        }
        string carpetaImagenes = Path.Combine(
            AppContext.BaseDirectory,
            "imagenes_productos");

        s.Configure<DiskImageOptions>(o => { o.Carpeta = carpetaImagenes; o.PosSettings = config.GetSection("PosSettings").Get<PosSettings>(); });

        s.AddSingleton<IImageRepository, DiskImageRepository>(); // sin AddHttpClient

        s.Configure<PosSettings>(
        config.GetSection("PosSettings"));

        s.AddSingleton<CartService>();
        s.AddSingleton<KioskService>();
        s.AddSingleton<NavigationService>();
        s.AddSingleton<BackgroundService>();
        s.AddSingleton<IConfiguration>(config);
        s.AddSingleton<IXMLService, XMLService>();
        s.AddSingleton<PosCartSyncService>();
        s.AddSingleton<IImageCache, MemoryImageCache>();         // singleton — vive toda la app
        s.AddSingleton<IImageRepository, DiskImageRepository>(); // singleton — sin estado mutable
        s.AddSingleton<IImageLoader, WpfBitmapLoader>();         // singleton — sin estado
        s.AddSingleton<IImageResolverService, ImageResolverService>();
        s.AddSingleton<ITouchKeyboardService, TouchKeyboardService>();
        s.Configure<ThemeConfig>(config.GetSection("Marca"));
        s.AddSingleton<IThemeProvider, MarcaProvider>();
        s.AddSingleton<IBarcodeScannerService, KeyboardWedgeBarcodeService>();
        s.AddSingleton<IDialogService, DialogService>();
        s.AddSingleton<IBuscadorProductoPorCodigo, ProductoBuscadorMock>();
        s.AddSingleton<ICategoriasService, CategoriasService>();
        // ---- Ventana y ViewModels ----
        s.AddSingleton<MainViewModel>();
        s.AddSingleton<MainWindow>();
        s.AddTransient<WelcomeViewModel>();
        s.AddTransient<MenuViewModel>();
        s.AddTransient<CustomizeView>();
        s.AddTransient<CustomizeViewModel>();
        s.AddTransient<CartViewModel>();
        s.AddTransient<PayViewModel>();
        s.AddTransient<CallbackViewModel>();
    }
}
