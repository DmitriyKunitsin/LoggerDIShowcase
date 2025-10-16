using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LessonNLog.logs
{
    public abstract class CustomLoggerConfigurator : ICustomLoggerConfigurator
    {
        // Имя логгера, используется для создания правила и таргета
        protected readonly string _loggerName;
        // Путь к файлу для записи логов
        public virtual string _filePath { get; set; }
        public virtual string Layout { get; set; } = "${longdate} [${level}] ${message} ${stacktrace} | ${callsite} line ${callsite-linenumber}  path [ ${callsite-filename} ]";
        /// <summary>
        /// Имя конфигуратора, должно быть задано в наследниках
        /// </summary>
        public virtual string Name { get; protected set; }
        /// <summary>
        /// Уровень начала логирования, определяющий важность сообщения.
        /// Должно быть задано в наследниках
        /// Возможные значения LogLevel в NLog:
        /// - Trace   : самый подробный уровень, используется для детального отладки.
        /// - Debug   : отладочная информация, полезная для диагностики.
        /// - Info    : информационные сообщения о нормальной работе приложения.
        /// - Warn    : предупреждения о потенциальных проблемах.
        /// - Error   : ошибки, которые не прервали работу приложения.
        /// - Fatal   : критические ошибки, приводящие к сбою приложения.
        /// - Off     : отключение логирования.
        /// - Default == Trace
        /// </summary>
        public virtual LogLevel LogLevel { get; set; } = LogLevel.Trace;

        /// <summary>
        /// Конструктор, инициализирует имя логгера и путь к файлу
        /// </summary>
        /// <param name="loggerName">Имя логгера</param>
        /// <param name="filePath">Путь к файлу логов</param>
        public CustomLoggerConfigurator(string loggerName, string filePath)
        {
            Name = loggerName;
            _loggerName = loggerName;
            _filePath = Path.GetFullPath(Path.Combine(Path.GetFullPath(filePath), $"{loggerName}.log"));
        }
        public CustomLoggerConfigurator()
        {
            Name = this.GetType().Name;
            _loggerName = this.GetType().Name;
            _filePath = Path.GetFullPath(Path.Combine(Path.GetFullPath(@"C:\Users\d.kunicin\source\repos\LessonNLog\logs\logs_txt"), $"{this.GetType().Name}.log"));
        }
        /// <summary>
        /// Конструктор, инициализирует путь к файлу
        /// Имя вставляет класса который вызвал
        /// </summary>
        /// <param name="loggerName">Имя логгера</param>
        /// <param name="filePath">Путь к файлу логов</param>
        public CustomLoggerConfigurator(string filePath)
        {
            Name = this.GetType().Name;
            _loggerName = this.GetType().Name;
            _filePath = Path.GetFullPath(Path.Combine(Path.GetFullPath(filePath), $"{this.GetType().Name}.log"));
        }
        /// <summary>
        /// Виртуальная базовая реализация настройки конфигурации.
        /// Добавляет файловый таргет с базовым layout.
        /// </summary>
        /// <param name="config"></param>
        public virtual void Configure(LoggingConfiguration config)
        {
            AddFileTarget(config);
        }
        /// <summary>
        /// Вспомогательный метод для добавления файлового таргета и правила в конфигурацию.
        /// Использует имя логгера, уровень логирования и путь к файлу из полей класса.
        /// </summary>
        /// <param name="config">Объект конфигурации NLog</param>
        /// <param name="layout">
        /// Формат вывода лог-сообщений.
        /// Ссылка на описание доступных параметров: 
        /// https://nlog-project.org/config/?tab=layout-renderers
        /// Пример параметров : "${longdate} [${level}] ${message}"
        /// </param>
        private void AddFileTarget(LoggingConfiguration config)
        {
            // Создание файла таргета с уникальным именем
            var fileTarget = new FileTarget($"{_loggerName}FileTarget")
            {
                FileName = _filePath,// Путь к файлу логов
                Layout = Layout // Формат записи логов
            };
            // Добавляем таргет в конфигурацию
            config.AddTarget(fileTarget);
            // Создаем правило для логгера с именем _loggerName,
            // принимающее логи начиная с уровня Trace
            var rule = new LoggingRule(_loggerName, LogLevel, fileTarget);
            config.LoggingRules.Add(rule);
        }

        public virtual Logger GetLogger()
        {
            return LogManager.GetLogger(Name);
        }
    }
}
