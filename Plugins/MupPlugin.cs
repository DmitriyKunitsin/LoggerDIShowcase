using Autofac.Features.Indexed;
using LessonNLog.logs;
using LessonNLog.logs.Loggers;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LessonNLog.Plugins
{
    public class MupPlugin : APlugin
    {
        public MupPlugin(IIndex<string, ICustomLoggerConfigurator> loggers) : base(loggers[nameof(LoggerMUP)])
        {
        }

        protected override Logger _logger { get; set; }
    }
}
