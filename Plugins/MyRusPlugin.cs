using Autofac.Features.Indexed;
using LessonNLog.logs;
using LessonNLog.logs.Loggers;
using NLog;

namespace LessonNLog.Plugins
{
    public class MyRusPlugin : APlugin
    {
        public MyRusPlugin(IIndex<string, ICustomLoggerConfigurator> loggers) : base(loggers[nameof(LoggerRus)])
        {
        }

        protected override Logger _logger { get ; set ; }
    }
}
