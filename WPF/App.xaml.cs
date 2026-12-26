using System.Windows;
using System.Windows.Threading;
using WPF.Services;

namespace WPF
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
            QuestPDF.Settings.ThrowOnMissingFontFamilies = false;

            Logger.Info("WPF-клиент запущен");

            DispatcherUnhandledException += (_, args) =>
            {
                Logger.Error("Необработанное исключение UI", args.Exception);
                MessageBox.Show($"Ошибка: {args.Exception.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true;
            };

            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            {
                if (args.ExceptionObject is Exception ex)
                    Logger.Error("Необработанное исключение AppDomain", ex);
            };

            TaskScheduler.UnobservedTaskException += (_, args) =>
            {
                Logger.Error("Необработанное исключение Task", args.Exception);
                args.SetObserved();
            };
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Logger.Info("WPF-клиент завершён");
            base.OnExit(e);
        }
    }
}