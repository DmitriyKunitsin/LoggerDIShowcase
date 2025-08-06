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
    public class OtherPlugin : APlugin
    {
        protected override Logger _logger { get; set; }
        public OtherPlugin(IIndex<string, ICustomLoggerConfigurator> loggers) : base(loggers[nameof(LoggerExample)])
        {

        }
    }
}
