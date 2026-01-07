using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GiveFullAccessToFileOrDirectory : RequestHandler<GiveFullAccessToFileOrDirectory.Request, Notification>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Notification>
		{
			public Request(string path)
			{
				Path = path;
			}

			public string Path { get; }
		}

		protected override Notification Handle(Request request)
		{
			try
			{
				GrantFullAccess(request.Path);
			}
			catch (Exception exception)
			{
				return Notification.ErrorFor(exception.Message);
			}
			return Notification.Empty;
		}

		private static void GrantFullAccess(string fullPath)
		{
			var dInfo = new DirectoryInfo(fullPath);
			var dSecurity = dInfo.GetAccessControl();
			dSecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.FullControl, InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit, PropagationFlags.NoPropagateInherit, AccessControlType.Allow));
			dInfo.SetAccessControl(dSecurity);
		}
	}
}