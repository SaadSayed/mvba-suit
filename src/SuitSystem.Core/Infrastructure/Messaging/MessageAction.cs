namespace SuitSystem.Core.Infrastructure.Messaging
{
	public static class MessageAction
	{
		public const string Unchanged = "Unchanged";
		public const string Changed = "Changed";
		public const string Added = "Added";
		public const string Removed = "Removed";
		public const string PreservedNoUpdate = "PreservedNoUpdate"; // bugz: 60790
		public const string PreservedUpdate = "PreservedUpdate"; // bugz: 49541 
	}
}