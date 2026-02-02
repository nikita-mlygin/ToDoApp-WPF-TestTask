using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using System.Globalization;
using System.IO;
using System.Windows;
using TodoApp.Core.Abstractions;
using TodoApp.Core.Dialog;
using TodoApp.Core.Navigation;
using TodoApp.Features.Tasks.Dashboard;
using TodoApp.Features.Tasks.ListView;
using TodoApp.Features.Tasks.Print;
using TodoApp.Features.Tasks.Sync;
using TodoApp.Features.Tasks.TasksPage;
using TodoApp.Infrastructure;
using TodoApp.Infrastructure.Tasks;
namespace TodoApp;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public sealed partial class App : Application, IDesignTimeDbContextFactory<TodoAppDbContext>
{
    private IServiceProvider _serviceProvider = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        var culture = new CultureInfo("ru-RU");

        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;

        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(
                System.Windows.Markup.XmlLanguage.GetLanguage(culture.IetfLanguageTag)));

        base.OnStartup(e);

        // создаем контейнер внедрения зависимостей
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);

        _serviceProvider = serviceCollection.BuildServiceProvider();

        var mainWindowVm = _serviceProvider.GetRequiredService<MainViewModel>();
        var mainWindow = new MainWindow
        {
            DataContext = mainWindowVm
        };

        mainWindow.Show();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddLogging();

        services.AddDbContext<TodoAppDbContext>(options =>
        {
            options.UseSqlite(
                $"Data Source={GetDatabasePath()}"
            );
        });


        services.AddTransient<MainViewModel>();
        services.AddTransient<TasksPageViewModel>();
        services.AddTransient<DashboardViewModel>();

        services.AddSingleton<DialogService>();
        services.AddSingleton<IDashboardStatsService, DashboardStatsService>();
        services.AddSingleton<ITaskSyncService, TasksSyncService>();
        services.AddSingleton<IPrintService, PrintService>();

        services.AddRefitClient<IExternalTasksApi>()
        .ConfigureHttpClient(c =>
        {
            c.BaseAddress = new Uri("http://localhost:5236");
        });


        services.AddScoped<Navigator>(s =>
        {
            return new(type =>
            {
                return (BasePageViewModel)s.GetRequiredService(type);
            });
        });
    }

    static string GetDatabasePath()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TodoApp"
        );

        Directory.CreateDirectory(folder);

        return Path.Combine(folder, "todo.db");
    }

    TodoAppDbContext IDesignTimeDbContextFactory<TodoAppDbContext>.CreateDbContext(string[] args)
    {
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);
        _serviceProvider = serviceCollection.BuildServiceProvider();
        return _serviceProvider.GetRequiredService<TodoAppDbContext>();
    }
}
