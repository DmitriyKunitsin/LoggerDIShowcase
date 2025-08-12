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

        Assembly assembly = Assembly.GetExecutingAssembly();
        builder.RegisterAssemblyTypes(assembly)
            .Where(t => t.Name.EndsWith("Plugin"));
        //builder.RegisterType<MyRusPlugin>()
        //    .OnActivated(e => e.Instance.DoWork());
        //builder.RegisterType<OtherPlugin>()
        //    .OnActivated(e => e.Instance.DoWork());
        //builder.RegisterType<MupPlugin>()
        //    .OnActivated(e => e.Instance.DoWork());

        var container = builder.Build();

        MyRusPlugin myPlugins = container.Resolve<MyRusPlugin>();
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