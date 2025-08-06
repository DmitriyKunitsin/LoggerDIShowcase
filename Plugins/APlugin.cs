using LessonNLog.logs;
using NLog;
using NLog.Config;

namespace LessonNLog.Plugins
{
    public abstract class APlugin
    {
        private readonly ICustomLoggerConfigurator _loggerConfiguration;
        protected abstract Logger _logger { get; set; }
        public APlugin(ICustomLoggerConfigurator logger)
        {
            _loggerConfiguration = logger;
            DoWork();
        }
        public virtual void WriteInfo(string message)
        {
            _logger.Info($"{this.GetType().Name} произошло событие уровня Info : {message}");
        }
        public virtual void WriteInfo(string message ,string nameofClass)
        {
            _logger.Info($"В {nameofClass} произошло событие уровня Info : {message}");
        }
        public virtual void WriteDebug(string message)
        {
            _logger.Debug($"{this.GetType().Name} произошло событие уровня Debug : {message}");
        }
        public virtual void WriteDebug(string message, string nameofClass)
        {
            _logger.Debug($"В {nameofClass} произошло событие уровня Debug : {message}");
        }
        public virtual void DoWork()
        {
            var config = LogManager.Configuration ?? new LoggingConfiguration();
            _loggerConfiguration.Configure(config);
            LogManager.Configuration = config;

            _logger = _loggerConfiguration.GetLogger();
        }
    }
}
