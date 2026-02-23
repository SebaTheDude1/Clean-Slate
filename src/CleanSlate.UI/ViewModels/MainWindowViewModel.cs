using System;
using System.Windows.Input;
using CleanSlate.Core.Interfaces;
using CleanSlate.Core.Models;
using Prism.Commands;
using Prism.Mvvm;

namespace CleanSlate.UI.ViewModels
{
    /// <summary>
    /// ViewModel for the main application window
    /// </summary>
    public class MainWindowViewModel : BindableBase
    {
        private readonly ICleanSlateService _cleanSlateService;
        private readonly ILocalAIService _aiService;

        private SystemState _currentState = new();
        private FrameworkStatus _frameworkStatus = new();
        private string _commandText = string.Empty;
        private string _currentViewTitle = "Dashboard";

        public MainWindowViewModel(
            ICleanSlateService cleanSlateService,
            ILocalAIService aiService)
        {
            _cleanSlateService = cleanSlateService ?? throw new ArgumentNullException(nameof(cleanSlateService));
            _aiService = aiService ?? throw new ArgumentNullException(nameof(aiService));

            // Initialize commands
            NavigateCommand = new DelegateCommand<string>(OnNavigate);
            MorphCommand = new DelegateCommand(OnMorph, CanMorph);
            SanitizeCommand = new DelegateCommand(OnSanitize, CanSanitize);
            ExecuteCommandCommand = new DelegateCommand(OnExecuteCommand, CanExecuteCommand);

            // Initialize state
            _currentState = new SystemState();
            _frameworkStatus = new FrameworkStatus();
        }

        // Properties
        public SystemState CurrentState
        {
            get => _currentState;
            set => SetProperty(ref _currentState, value);
        }

        public FrameworkStatus FrameworkStatus
        {
            get => _frameworkStatus;
            set => SetProperty(ref _frameworkStatus, value);
        }

        public string CommandText
        {
            get => _commandText;
            set
            {
                SetProperty(ref _commandText, value);
                (ExecuteCommandCommand as DelegateCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string CurrentViewTitle
        {
            get => _currentViewTitle;
            set => SetProperty(ref _currentViewTitle, value);
        }

        // Commands
        public ICommand NavigateCommand { get; }
        public ICommand MorphCommand { get; }
        public ICommand SanitizeCommand { get; }
        public ICommand ExecuteCommandCommand { get; }

        // Command implementations
        private void OnNavigate(string viewName)
        {
            try
            {
                CurrentViewTitle = viewName;
            }
            catch (Exception)
            {
                // Log error if needed
            }
        }

        private async void OnMorph()
        {
            try
            {
                await _cleanSlateService.MorphToNewIdentityAsync();
                CurrentState = _cleanSlateService.GetCurrentState();
            }
            catch (Exception)
            {
                // Handle error
            }
        }

        private bool CanMorph()
        {
            return _frameworkStatus.IsOperational;
        }

        private async void OnSanitize()
        {
            try
            {
                await _cleanSlateService.SanitizeSystemAsync();
                CurrentState = _cleanSlateService.GetCurrentState();
            }
            catch (Exception)
            {
                // Handle error
            }
        }

        private bool CanSanitize()
        {
            return _frameworkStatus.IsOperational;
        }

        private async void OnExecuteCommand()
        {
            if (string.IsNullOrWhiteSpace(CommandText))
                return;

            try
            {
                var response = await _aiService.ProcessCommandAsync(CommandText);

                // Handle the response (could show in a notification area)

                // Clear the command text
                CommandText = string.Empty;
            }
            catch (Exception)
            {
                // Handle error
            }
        }

        private bool CanExecuteCommand()
        {
            return _frameworkStatus.IsOperational && !string.IsNullOrWhiteSpace(CommandText);
        }

        // Public methods for external updates
        public void UpdateState()
        {
            try
            {
                CurrentState = _cleanSlateService.GetCurrentState();
                FrameworkStatus = _cleanSlateService.GetStatus();
            }
            catch (Exception)
            {
                // Handle error
            }
        }

        public void SaveApplicationState()
        {
            try
            {
                // Save any application state if needed
            }
            catch (Exception)
            {
                // Handle error
            }
        }
    }
}