using System;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.InversionOfControl;

namespace SuitSystem.Core.Common.Extensions
{
	public static class ILogExtensions
	{

		public static void Log(this ILog log, NotificationSeverity severity, string logMessage)
		{
			logMessage = IoCUtility.GetInstance<IMediator>().Send(new GetMachineNameLineForLog.Request()).Result + logMessage;
			switch (severity)
			{
				default:
				case NotificationSeverity.Info:
					if (log.IsInfoEnabled)
					{
						log.Info(logMessage);
					}
					else
					{
						Console.WriteLine("INFO: " + logMessage);
					}
					break;
				case NotificationSeverity.Warning:
					if (log.IsWarnEnabled)
					{
						log.Warn(logMessage);
					}
					else
					{
						Console.WriteLine("WARN: " + logMessage);
					}
					break;
				case NotificationSeverity.Error:
					if (log.IsErrorEnabled)
					{
						log.Error(logMessage);
					}
					else
					{
						Console.WriteLine("ERROR: " + logMessage);
					}
					break;
			}
		}

		public static void Log(this ILog log, NotificationSeverity severity, Exception exception)
		{
			var logMessage = IoCUtility.GetInstance<IMediator>().Send(new GetMachineNameLineForLog.Request()).Result;

			switch (severity)
			{
				default:
				case NotificationSeverity.Info:
					if (log.IsInfoEnabled)
					{
						log.Info(logMessage, exception);
					}
					else
					{
						Console.WriteLine("INFO: " + logMessage + " - " + exception.Message);
					}
					break;
				case NotificationSeverity.Warning:
					if (log.IsWarnEnabled)
					{
						log.Warn(logMessage, exception);
					}
					else
					{
						Console.WriteLine("WARN: " + logMessage + " - " + exception.Message);
					}
					break;
				case NotificationSeverity.Error:
					if (log.IsErrorEnabled)
					{
						log.Error(logMessage, exception);
					}
					else
					{
						Console.WriteLine("ERROR: " + logMessage + " - " + exception.Message);
					}
					break;
			}
		}

		public static void Log(this ILog log, NotificationSeverity severity, string logMessage, Exception exception)
		{
			logMessage = IoCUtility.GetInstance<IMediator>().Send(new GetMachineNameLineForLog.Request()).Result + (logMessage ?? "");
			switch (severity)
			{
				default:
				case NotificationSeverity.Info:
					if (log.IsInfoEnabled)
					{
						log.Info(logMessage, exception);
					}
					else
					{
						Console.WriteLine("INFO: " + logMessage + " - " + exception.Message);
					}
					break;
				case NotificationSeverity.Warning:
					if (log.IsWarnEnabled)
					{
						log.Warn(logMessage, exception);
					}
					else
					{
						Console.WriteLine("WARN: " + logMessage + " - " + exception.Message);
					}
					break;
				case NotificationSeverity.Error:
					if (log.IsErrorEnabled)
					{
						log.Error(logMessage, exception);
					}
					else
					{
						Console.WriteLine("ERROR: " + logMessage + " - " + exception.Message);
					}
					break;
			}
		}
	}
}