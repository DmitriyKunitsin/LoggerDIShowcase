using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LessonNLog.logs.Loggers
{
    public class LoggerRus : CustomLoggerConfigurator
    {
        public LoggerRus() : base()
        {
        }
        public LoggerRus(string filePath) : base(nameof(LoggerRus), filePath)
        {
        }
        public LoggerRus(string logName , string filePath, LogLevel logLevel) : base(logName, filePath)
        {
            LogLevel = logLevel;
        }
        public override void Configure(LoggingConfiguration config)
        {
            
            var fileTarget = new FileTarget($"{Name}FileTarget")
            {
                FileName = _filePath,
                Layout = Layout,
            };
            config.AddTarget(fileTarget);

            var rule = new LoggingRule(_loggerName, LogLevel, fileTarget);
            config.LoggingRules.Add(rule);
        }
    }
}
