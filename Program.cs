using Autofac;
using LessonNLog.logs.Loggers;
using LessonNLog.Plugins;
using NLog;
using NLog.Config;
using System.Diagnostics;
using System.Reflection;

public class Program
{
    public static void Main()
    {

        var builder = new ContainerBuilder();

        builder.RegisterModule<LoggingModule>();
        builder.RegisterType<MyPluginsRus>();
        builder.RegisterType<OtherPlugin>();
        builder.RegisterType<MupPlugin>();

        var container = builder.Build();

        MyPluginsRus myPlugins = container.Resolve<MyPluginsRus>();
        OtherPlugin otherPlugin = container.Resolve<OtherPlugin>();
        MupPlugin mupPlugin = container.Resolve<MupPlugin>();

        Console.WriteLine("Начало логирования");
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine($"Логирование {i}");
            myPlugins.WriteInfo($"Инициализация {i}");
            otherPlugin.WriteDebug($"Инициализация {i}");
            mupPlugin.WriteInfo($"Инициализация MUPA {i}");
            Thread.Sleep(500);
        }

    }
}