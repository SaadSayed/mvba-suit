using System;

namespace SuitSystem.Core.Service.CaseIndexWindowsService
{
	[Serializable]
	public class CaseIndexWindowsServiceNotRunningException : Exception
	{
		public CaseIndexWindowsServiceNotRunningException()
			: base("The Case Index Windows Service does not appear to be running.")
		{
		}

		public CaseIndexWindowsServiceNotRunningException(string message)
			: base(message)
		{
		}

		public CaseIndexWindowsServiceNotRunningException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}