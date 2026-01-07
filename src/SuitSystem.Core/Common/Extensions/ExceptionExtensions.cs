using System;
using System.Web;

using Elmah;

using log4net;

using MvbaCore;

using SuitSystem.Core.Service;

namespace SuitSystem.Core.Common.Extensions
{
	public static class ExceptionExtensions
	{
		// ReSharper disable once PossibleNullReferenceException
		private static readonly ILog Logger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

		public static bool LogToElmah(this Exception exception)
		{
			var context = HttpContext.Current;
			if (context is null)
			{
				Logger.Log(NotificationSeverity.Error, exception);
				return false;
			}
			var signal = ErrorSignal.FromContext(context);
			if (signal is null)
			{
				Logger.Log(NotificationSeverity.Error, exception);
				return false;
			}
			try
			{
				signal.Raise(exception, context);
			}
			catch
			{
			}
			return true;
		}
	}
}