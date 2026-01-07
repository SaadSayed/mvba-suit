using System;
using System.Diagnostics;
using System.Threading;

namespace SuitSystem.Core.Utilities
{
	public static class Repeat
	{
		public static void Until(Func<bool> func, int secondsToWait = 10)
		{
			Exception lastException = null;
			var stopWatch = new Stopwatch();
			stopWatch.Start();
			while(stopWatch.Elapsed.TotalSeconds < secondsToWait)
			{
				try
				{
					if (func())
					{
						return;
					}
				}
				catch (Exception ex)
				{
					lastException = ex;
				}
				new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(333));
			}
			if (lastException is null)
			{
				throw new Exception("state being waited upon never happened.");
			}
			throw new Exception("state being waited upon never happened.", lastException);
		}
	}
}