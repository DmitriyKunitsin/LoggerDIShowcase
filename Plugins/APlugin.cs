using Autofac.Features.Indexed;
using LessonNLog.logs;
using LessonNLog.logs.Loggers;
using NLog;
using NLog.Config;
using System.Diagnostics;
using System.Text;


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
        public APlugin(string key, IIndex<string, ICustomLoggerConfigurator> loggers)
        {
            _loggerConfiguration = loggers.TryGetValue(key, out ICustomLoggerConfigurator? logger) ? logger : new LoggerBase();
            DoWork();
        }
        public virtual void WriteInfo(string message)
        {
            _logger.Info($"{this.GetType().Name} произошло событие уровня Info : {message}");
        }
        public virtual void WriteInfo(string message, string nameofClass)
        {
            _logger.Info($"В {nameofClass} произошло событие уровня Info : {message}");
        }
        /// <summary>
        /// Метод возвращает трейсинг стека вызова в виду сформированой строки через билдер
        /// </summary>
        /// <returns></returns>
        private string GetCallingStackTrace()
        {
            StackTrace st = new StackTrace(true);
            var stringBuilder = new StringBuilder();
            for (int i = st.FrameCount; i >= 2; i--)
            {
                StackFrame sf = st?.GetFrame(i);
                if (sf == null)
                {
                    continue;
                }
                stringBuilder.Append($"On path : [{sf.GetFileName()}] ");
                stringBuilder.Append($"in file : [{sf.GetMethod()?.DeclaringType?.Name ?? "Unknown"}] ");
                stringBuilder.Append($"on method : [{sf?.GetMethod()}] ");
                stringBuilder.Append($"in line : [{sf.GetFileLineNumber()}]");
                stringBuilder.AppendLine();
            }
            return stringBuilder.ToString();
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
