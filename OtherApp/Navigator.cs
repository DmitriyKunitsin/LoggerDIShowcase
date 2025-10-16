using Autofac;
using Autofac.Features.Indexed;
using LessonNLog.logs;
using LessonNLog.logs.Loggers;
using LessonNLog.Plugins;
using NLog;

namespace LessonNLog.OtherApp
{
    public class Navigator : APlugin
    {
        private string _msg = string.Empty;
        protected override Logger? _logger { get; set; }
        public Navigator(string msg, IIndex<string, ICustomLoggerConfigurator> loggers) : base(loggers[nameof(LoggerNavigator)])
        {
            this._msg = msg;
        }
        public void PrintMessage(string msg)
        {
            Console.WriteLine($"Navigator work! : {msg}");
            _logger?.Debug(msg);
        }
        public void PrintMessage()
        {
            Console.WriteLine($"Navigator work! : {_msg}");
            //WriteDebug(_msg);
            _logger?.Debug(_msg);
        }
    }
}
