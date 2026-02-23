using System;
using Microsoft.Extensions.Logging;

namespace CleanSlate.UI.Services
{
    public class GenericLogger<T> : ILogger<T>
    {
        private readonly ILogger _inner;

        // Prefer ILoggerFactory injection; fall back to App.GlobalLoggerFactory for resilience.
        public GenericLogger(ILoggerFactory? factory = null)
        {
            try
            {
                var loggerFactory = factory ?? App.GlobalLoggerFactory;
                _inner = loggerFactory?.CreateLogger(typeof(T)) ?? new NullLogger();
            }
            catch
            {
                _inner = new NullLogger();
            }
        }

        public IDisposable BeginScope<TState>(TState state) where TState : notnull => _inner.BeginScope(state);

        public bool IsEnabled(LogLevel logLevel) => _inner.IsEnabled(logLevel);

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) where TState : notnull
        {
            _inner.Log(logLevel, eventId, state, exception, formatter);
        }

        private class NullLogger : ILogger
        {
            public IDisposable BeginScope<TState>(TState state) where TState : notnull => NullScope.Instance;
            public bool IsEnabled(LogLevel logLevel) => false;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) where TState : notnull { }

            private class NullScope : IDisposable
            {
                public static NullScope Instance { get; } = new NullScope();
                public void Dispose() { }
            }
        }
    }
}
