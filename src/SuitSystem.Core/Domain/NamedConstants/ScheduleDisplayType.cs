using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class ScheduleDisplayType : NamedConstant<ScheduleDisplayType>
	{
		[DefaultKey]
		public static readonly ScheduleDisplayType ShowInTotal = new ScheduleDisplayType("total", "Show in Total only", 1);
		public static readonly ScheduleDisplayType ShowOnTractAndTotal = new ScheduleDisplayType("tract", "Show on Tract and Total", 2);

		private ScheduleDisplayType(string key, string description, int displayOrderNumber)
		{
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			Add(key, this);
		}

		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrderNumber { get; }
	}
}