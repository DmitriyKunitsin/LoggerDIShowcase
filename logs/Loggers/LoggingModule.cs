using Autofac;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LessonNLog.logs.Loggers
{
    public class LoggingModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            /* Logger MUP */
            builder.RegisterType<LoggerMUP>()
                .Named<ICustomLoggerConfigurator>(nameof(LoggerMUP))
                .WithParameter("filePath", @"C:\Users\d.kunicin\source\repos\LessonNLog\logs\logs_txt")
                .InstancePerDependency();

            /* Logger Example */
            builder.RegisterType<LoggerExample>()
                .Named<ICustomLoggerConfigurator>(nameof(LoggerExample))
                .WithParameter("filePath", @"C:\Users\d.kunicin\source\repos\LessonNLog\logs\logs_txt")
                .InstancePerDependency();
            
            /* Logger RUS */
            builder.RegisterType<LoggerRus>()
                .Named<ICustomLoggerConfigurator>(nameof(LoggerRus))
                .WithParameter("filePath", @"C:\Users\d.kunicin\source\repos\LessonNLog\logs\logs_txt")
                .InstancePerDependency();

            // TODO : Другие логгеры
        }
    }
}
