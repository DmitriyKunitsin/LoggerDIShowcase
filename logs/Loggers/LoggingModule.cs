using Autofac;
using NLog;

namespace LessonNLog.logs.Loggers
{
    public class LoggingModule : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<LoggerBase>()
                .Named<ICustomLoggerConfigurator>(nameof(LoggerMUP))
                .InstancePerDependency();
          
            builder.RegisterType<LoggerNavigator>()
                .Named<ICustomLoggerConfigurator>(nameof(LoggerNavigator))
                .InstancePerDependency();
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
                .OnActivated(
                    e =>
                    {
                        e.Instance.Layout = "${longdate} [${level}] | создано из регистрации типа |";
                        e.Instance._filePath = @$"C:\Users\d.kunicin\source\repos\LessonNLog\logs\logs_txt\{e.Instance.Name}.log";
                        e.Instance.LogLevel = LogLevel.Trace;
                    }
                    )
                .InstancePerDependency();

            // TODO : Другие логгеры


            ///* Проба регистрации по рефлексии*/
            //Assembly assembly = Assembly.GetExecutingAssembly();

            //builder.RegisterAssemblyTypes(assembly)
            //    .Where(t => t.Name.StartsWith("Logger"))
            //    .Named<ICustomLoggerConfigurator>(nameof())
            //    .AsImplementedInterfaces();


        }
    }
}
