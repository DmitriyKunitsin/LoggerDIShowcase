using Autofac;
using LessonNLog.logs.Loggers;
using LessonNLog.OtherApp;
using LessonNLog.Plugins;
using NLog;

public class Program
{
    public static void Main()
    {
        var builder = new ContainerBuilder();

        builder.RegisterModule<LoggingModule>();

        builder.RegisterType<MyRusPlugin>();
        builder.RegisterType<Navigator>();

        var container = builder.Build();

        //MyRusPlugin myPlugins = container.Resolve<MyRusPlugin>();
        //OtherPlugin otherPlugin = container.Resolve<OtherPlugin>();
        //MupPlugin mupPlugin = container.Resolve<MupPlugin>();

        Console.WriteLine("Начало логирования");
        for (int i = 0; i < 10; i++)
        {
            var navigator = container.Resolve<Navigator>(new NamedParameter("msg", i.ToString()));
            Console.WriteLine($"Логирование {i}");
            //myPlugins.WriteInfo($"Инициализация {i}");
            //otherPlugin.WriteDebug($"Инициализация {i}");
            //mupPlugin.WriteInfo($"Инициализация MUPA {i}");
            if (i % 2 == 0)
            {
                navigator.PrintMessage();
            }
            Thread.Sleep(500);
        }

    }
}