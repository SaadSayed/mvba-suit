using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Threading;

using JetBrains.Annotations;

using MvbaCore.Services;

namespace Tests.Fakes
{
	public interface ITestSystemService : ISystemService
	{
		void SetCurrentDateTime(DateTime? currentDateTime);
		void SetCurrentUser(IPrincipal principal);
	}

	[UsedImplicitly]
	public class SystemServiceShim : ITestSystemService
	{
		public static readonly int[] FileSystemLock = Array.Empty<int>();
		private static readonly Dictionary<int, ISystemService> ThreadFileSystems = new Dictionary<int, ISystemService>();

		public static void ResetThreadSystemService()
		{
			var id = Thread.CurrentThread.ManagedThreadId;
			if (ThreadFileSystems.ContainsKey(id))
			{
				ThreadFileSystems[id] = new SystemServiceFake();
			}
		}

		private static ISystemService GetSystemService()
		{
			var id = Thread.CurrentThread.ManagedThreadId;
			if (!ThreadFileSystems.TryGetValue(id, out var systemService))
			{
				lock (FileSystemLock)
				{
					if (!ThreadFileSystems.TryGetValue(id, out systemService))
					{
						systemService = new SystemServiceFake();
						ThreadFileSystems.Add(id, systemService);
					}
				}
			}
			return systemService;
		}


		public string GetLoginName(IPrincipal principal)
		{
			return GetSystemService().GetLoginName(principal);
		}

		public DateTime CurrentDateTime => GetSystemService().CurrentDateTime;

		public void SetCurrentDateTime(DateTime? currentDateTime)
		{
			((ITestSystemService)GetSystemService()).SetCurrentDateTime(currentDateTime);
		}
		public void SetCurrentUser(IPrincipal principal)
		{
			((ITestSystemService)GetSystemService()).SetCurrentUser(principal);
		}
	}
}