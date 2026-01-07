using System.Diagnostics.CodeAnalysis;

namespace SuitSystem.Core
{
	[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
	public class SessionInfo
	{
		public string Name { get; set; } 
		public bool IsAuthenticated { get; set; } 
		// ReSharper disable once IdentifierTypo
		public string AuthentcationType { get; set; } 
		public string SuitMessagesDir { get; set; } 
		public string TempDir { get; set; } 
	}
}