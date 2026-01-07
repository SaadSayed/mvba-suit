using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{

    public class DataloadLogEntry
	{
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string Source { get; set; }
        [CanBeNull]
		public string EndTime { get; set; }
		public string Name { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string StartTime { get; set; }
		public string Status { get; set; }
	}
}