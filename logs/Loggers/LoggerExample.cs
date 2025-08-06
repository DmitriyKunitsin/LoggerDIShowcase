using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LessonNLog.logs.Loggers
{
    public class LoggerExample : CustomLoggerConfigurator
    {
        public LoggerExample(string filePath) : base(nameof(LoggerExample), filePath)
        {
        }
        public override void Configure(LoggingConfiguration config)
        {
            // Вызываем базовую реализацию, чтобы добавить стандартный таргет
            base.Configure(config);
        }
    }
}
