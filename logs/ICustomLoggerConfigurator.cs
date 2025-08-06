using NLog;
using NLog.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LessonNLog.logs
{
    /// <summary>
    /// Интерфейс для конфигуратора логгера,
    /// который задает имя конфигуратора и метод настройки конфигурации NLog.
    /// </summary>
    public interface ICustomLoggerConfigurator
    {
        /// <summary>
        /// Уровень логирования, определяющий важность сообщения.
        /// Возможные значения LogLevel в NLog:
        /// - Trace   : самый подробный уровень, используется для детального отладки.
        /// - Debug   : отладочная информация, полезная для диагностики.
        /// - Info    : информационные сообщения о нормальной работе приложения.
        /// - Warn    : предупреждения о потенциальных проблемах.
        /// - Error   : ошибки, которые не прервали работу приложения.
        /// - Fatal   : критические ошибки, приводящие к сбою приложения.
        /// - Off     : отключение логирования.
        /// </summary>
        LogLevel LogLevel { get; }

        /// <summary>
        /// Имя конфигуратора (например, для идентификации или отображения)
        /// </summary>
        string Name { get; }
        /// <summary>
        /// Метод для настройки NLog конфигурации
        /// </summary>
        /// <param name="config">Объект конфигурации NLog</param>
        void Configure(LoggingConfiguration config);
        /// <summary>
        /// Новый метод для получения логера
        /// </summary>
        /// <returns></returns>
        Logger GetLogger();
    }
}
