using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LessonNLog.logs.Loggers
{
    public class LoggerMUP : CustomLoggerConfigurator
    {
        public LoggerMUP(string filePath) : base(filePath)
        {
        }
    }
}
