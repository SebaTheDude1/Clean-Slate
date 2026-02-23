using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using CleanSlate.Core.Interfaces;
using CleanSlate.Core.Services;
using CleanSlate.UI.ViewModels;
using CleanSlate.UI.Views;
using CleanSlate.EmailAutomation.Services;
using CleanSlate.ForensicCleanup.Services;
using CleanSlate.HardwareAbstraction.Services;
using CleanSlate.IdentityVault.Services;
using CleanSlate.LocalAI.Services;
using CleanSlate.NetworkRandomizer.Services;
using CleanSlate.Security.Services;
using CleanSlate.Infrastructure.Database;
using Microsoft.Extensions.Logging;
using CleanSlate.UI.Services;
using Prism.Ioc;
using Prism.Unity;
using Unity;

namespace CleanSlate.UI
{
    /// <summary>
    /// Prism bootstrapper for CleanSlate application
    /// </summary>
    public partial class App : Prism.Unity.PrismApplication
    {
        private ILogger<App>? _logger;
        public static ILoggerFactory? GlobalLoggerFactory { get; private set; }

        private static void WriteStartupLog(string message)
        {
            try
            {
                var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "cleanslate_startup.log");
                File.AppendAllText(path, DateTime.Now.ToString("o") + " " + message + Environment.NewLine);
            }
            catch { }
        }

        static App()
        {
            WriteStartupLog("App static constructor executed");
            try
            {
                AppDomain.CurrentDomain.FirstChanceException += (sender, e) =>
                {
                    try { WriteStartupLog("FirstChance: " + e.Exception.ToString()); } catch { }
                };
            }
            catch { }
        }

        public App()
        {
            WriteStartupLog("App instance constructor executed");
        }

        

        protected override Window CreateShell()
        {
            try
            {
                _logger?.LogInformation("Creating main window...");
                var mainWindow = Container.Resolve<MainWindow>();
                Console.WriteLine("INFO: Main window resolved successfully");
                _logger?.LogInformation("Main window created successfully");
                return mainWindow;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Failed to create main window");
                var createShellError = $"Failed to create application window: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}";
                Console.WriteLine(createShellError);
                MessageBox.Show(createShellError, "Startup Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
                throw new InvalidOperationException("Failed to create application window", ex);
            }
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            try
            {
                // Initialize a logger factory early so services that depend on ILogger<T> can be constructed
                var loggerFactory = new LoggerFactory();
                GlobalLoggerFactory = loggerFactory;
                containerRegistry.RegisterInstance<ILoggerFactory>(loggerFactory);

                // Register open-generic ILogger<> backed by our GenericLogger<>
                containerRegistry.RegisterSingleton(typeof(ILogger<>), typeof(CleanSlate.UI.Services.GenericLogger<>));

                // Also register concrete ILogger<T> instances for a couple critical services to be extra-safe
                containerRegistry.RegisterInstance<ILogger<HardwareAbstractionService>>(loggerFactory.CreateLogger<HardwareAbstractionService>());
                containerRegistry.RegisterInstance<ILogger<ProfileDatabase>>(loggerFactory.CreateLogger<ProfileDatabase>());

                _logger?.LogInformation("Starting service registration...");

                // Register services one by one with individual error handling
                try
                {
                    _logger?.LogInformation("Registering CleanSlateService...");
                    containerRegistry.RegisterSingleton<ICleanSlateService, CleanSlateService>();
                    _logger?.LogInformation("CleanSlateService registered successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to register CleanSlateService - this may cause network issues");
                    throw;
                }

                try
                {
                    _logger?.LogInformation("Registering LocalAIService...");
                    containerRegistry.RegisterSingleton<ILocalAIService, LocalAIService>();
                    _logger?.LogInformation("LocalAIService registered successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to register LocalAIService - this may cause AI functionality issues");
                    throw;
                }

                try
                {
                    _logger?.LogInformation("Registering IdentityVaultService...");
                    containerRegistry.RegisterSingleton<IIdentityVaultService, IdentityVaultService>();
                    // Also register the UI-side IdentityVaultService implementation (used by the UI page)
                    containerRegistry.RegisterSingleton<CleanSlate.UI.Services.IdentityVaultService>();
                    // Register LaunchService singleton so UI pages can share Playwright sessions
                    containerRegistry.RegisterSingleton<LaunchService>();
                    _logger?.LogInformation("IdentityVaultService registered successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to register IdentityVaultService - this may cause database issues");
                    throw;
                }

                try
                {
                    _logger?.LogInformation("Registering SecurityService...");
                    containerRegistry.RegisterSingleton<ISecurityService, SecurityService>();
                    _logger?.LogInformation("SecurityService registered successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to register SecurityService - this may cause security issues");
                    throw;
                }

                try
                {
                    _logger?.LogInformation("Registering NetworkRandomizerService...");
                    containerRegistry.RegisterSingleton<INetworkRandomizerService, NetworkRandomizerService>();
                    _logger?.LogInformation("NetworkRandomizerService registered successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to register NetworkRandomizerService - this is likely causing the network stop error");
                    throw;
                }

                try
                {
                    _logger?.LogInformation("Registering ForensicCleanupService...");
                    containerRegistry.RegisterSingleton<IForensicCleanupService, ForensicCleanupService>();
                    _logger?.LogInformation("ForensicCleanupService registered successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to register ForensicCleanupService - this may cause file system issues");
                    throw;
                }

                try
                {
                    _logger?.LogInformation("Registering EmailAutomationService...");
                    containerRegistry.RegisterSingleton<IEmailAutomationService, EmailAutomationService>();
                    _logger?.LogInformation("EmailAutomationService registered successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to register EmailAutomationService - this may cause email functionality issues");
                    throw;
                }

                try
                {
                    _logger?.LogInformation("Registering HardwareAbstractionService...");
                    containerRegistry.RegisterSingleton<IHardwareAbstractionService, HardwareAbstractionService>();
                    _logger?.LogInformation("HardwareAbstractionService registered successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to register HardwareAbstractionService - this may cause hardware access issues");
                    throw;
                }

                try
                {
                    _logger?.LogInformation("Registering ProfileDatabase (IProfileDatabase) ...");
                    var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CleanSlate", "CleanSlate.db");
                    try
                    {
                        var profileDbInstance = new ProfileDatabase(dbPath, Container.Resolve<ISecurityService>(), GlobalLoggerFactory?.CreateLogger<ProfileDatabase>() ?? new Microsoft.Extensions.Logging.LoggerFactory().CreateLogger<ProfileDatabase>());
                        containerRegistry.RegisterInstance<CleanSlate.Infrastructure.Database.IProfileDatabase>(profileDbInstance);
                    }
                    catch (Exception regEx)
                    {
                        _logger?.LogError(regEx, "Failed to construct ProfileDatabase instance for registration");
                        throw;
                    }
                    _logger?.LogInformation("IProfileDatabase registered successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to register IProfileDatabase - this may cause identity vault issues");
                    throw;
                }

                // Register view models
                try
                {
                    _logger?.LogInformation("Registering MainWindowViewModel...");
                    containerRegistry.RegisterForNavigation<MainWindowViewModel>();
                    _logger?.LogInformation("MainWindowViewModel registered successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to register MainWindowViewModel");
                    throw;
                }
                
                _logger?.LogInformation("All services registered successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Failed to register services - this is causing the application to stop");
                throw;
            }
        }

        protected override void ConfigureViewModelLocator()
        {
            base.ConfigureViewModelLocator();
            _logger?.LogInformation("ViewModel locator configured");
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                WriteStartupLog("OnStartup: starting");
                // Set up exception handling
                AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
                Dispatcher.CurrentDispatcher.UnhandledException += Dispatcher_UnhandledException;

                // Initialize logging
                var loggerFactory = new LoggerFactory();
                _logger = loggerFactory.CreateLogger<App>();

                _logger.LogInformation("Clean Slate Framework started successfully");
                WriteStartupLog("OnStartup: logger initialized");
                
                // Force immediate service registration to catch any issues
                _logger.LogInformation("Forcing immediate service registration to identify issues...");
                try
                {
                    WriteStartupLog("OnStartup: forcing service resolution");
                    // Try to resolve a service immediately to force registration
                    WriteStartupLog("Resolving ICleanSlateService");
                    var cleanSlateService = Container.Resolve<ICleanSlateService>();
                    _logger.LogInformation("CleanSlateService resolved successfully");
                    WriteStartupLog("ICleanSlateService resolved");
                    
                    WriteStartupLog("Resolving INetworkRandomizerService");
                    var networkService = Container.Resolve<INetworkRandomizerService>();
                    _logger.LogInformation("NetworkRandomizerService resolved successfully");
                    WriteStartupLog("INetworkRandomizerService resolved");
                    
                    WriteStartupLog("Resolving IIdentityVaultService");
                    var identityService = Container.Resolve<IIdentityVaultService>();
                    _logger.LogInformation("IdentityVaultService resolved successfully");
                    WriteStartupLog("IIdentityVaultService resolved");
                    
                    _logger.LogInformation("All critical services resolved successfully - no immediate issues detected");
                    WriteStartupLog("All critical services resolved successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Service resolution failed during startup - this is causing the application to stop");
                    // Force a visible error dialog with maximum detail
                    var errorMessage = $"CRITICAL ERROR: Service initialization failed\n\nService: {ex.Source}\nError: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}";
                    WriteStartupLog("Service resolution exception: " + ex.ToString());
                    Console.WriteLine(errorMessage);
                    MessageBox.Show(errorMessage, "CRITICAL SERVICE ERROR", 
                        MessageBoxButton.OK, MessageBoxImage.Stop);
                    Shutdown(1);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Failed to start Clean Slate Framework");
                // Force a visible error dialog with maximum detail
                var errorMessage = $"CRITICAL ERROR: Application startup failed\n\nError: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}";
                Console.WriteLine(errorMessage);
                MessageBox.Show(errorMessage, "CRITICAL STARTUP ERROR", 
                    MessageBoxButton.OK, MessageBoxImage.Stop);
                Shutdown(1);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                // Attempt to save any active Playwright sessions via the shared LaunchService
                try
                {
                    var launchService = Container.Resolve<LaunchService>();
                    var identityService = Container.Resolve<IIdentityVaultService>();
                    try
                    {
                        foreach (var p in identityService.ListProfiles())
                        {
                            try { launchService.SaveProfileStateAsync(p.Id).GetAwaiter().GetResult(); } catch { }
                            try { launchService.CloseProfileAsync(p.Id).GetAwaiter().GetResult(); } catch { }
                        }
                    }
                    catch { }
                }
                catch { }

                _logger?.LogInformation("Clean Slate Framework shutdown successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error during shutdown");
            }
            finally
            {
                base.OnExit(e);
            }
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            _logger?.LogError(ex, "Unhandled exception in AppDomain");
            
            if (!e.IsTerminating)
            {
                MessageBox.Show($"An unexpected error occurred: {ex?.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Dispatcher_UnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            _logger?.LogError(e.Exception, "Unhandled exception in Dispatcher");
            
            MessageBox.Show($"An unexpected error occurred: {e.Exception.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
            
            e.Handled = true;
        }
    }
}
