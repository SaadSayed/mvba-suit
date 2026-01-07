using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class EventStatusType : NamedConstant<EventStatusType>
	{
		public static readonly EventStatusType Minimal = new EventStatusType("minimal");
		public static readonly EventStatusType Status = new EventStatusType("status");
		public static readonly EventStatusType Verbose = new EventStatusType("verbose");

		private EventStatusType(string key)
		{
			Add(key, this);
		}
	}
}