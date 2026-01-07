using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SettingEventType : NamedConstant<SettingEventType>
	{
		public static readonly SettingEventType CaseAdded = new SettingEventType("caseaddedtosetting", "Case Added to Setting", EventCategoryType.SettingEvents, "Case {0} added to setting", true, 1, EventStatusType.Minimal);
		public static readonly SettingEventType CaseRemoved = new SettingEventType("caseremovedfromsetting", "Case Removed from Setting", EventCategoryType.SettingEvents, "Case {0} removed from setting", true, 2, EventStatusType.Minimal);
		public static readonly SettingEventType CaseWithdrawn = new SettingEventType("casewithdrawnfromsetting", "Case Withdrawn from Setting", EventCategoryType.SettingEvents, "Case {0} withdrawn from setting", true, 3, EventStatusType.Minimal);
		public static readonly SettingEventType CaseReinstated = new SettingEventType("casereinstatedinsetting", "Case Reinstated in Setting", EventCategoryType.SettingEvents, "Case {0} reinstated in setting", true, 4, EventStatusType.Minimal);
		public static readonly SettingEventType Comment = new SettingEventType("settingcomment", "Comment", EventCategoryType.Comments, "{0}", false, 5, EventStatusType.Minimal);
		public static readonly SettingEventType DocumentCreated = new SettingEventType("documentcreated", "Created", EventCategoryType.Documents, "{0} Created", false, 1, EventStatusType.Minimal);
		[DefaultKey]
		public static readonly SettingEventType SettingCreated = new SettingEventType("settingcreated", "Setting Created", EventCategoryType.SettingEvents, "{0}", false, 0, EventStatusType.Status);
		public static readonly SettingEventType JudgmentPosted = new SettingEventType("judgmentposted", "Judgment Posted", EventCategoryType.SettingEvents, "Judgment posted for Case {0}", true, 3, EventStatusType.Minimal);
		public static readonly SettingEventType JudgmentReversed = new SettingEventType("judgmentreversed", "Judgment Reversed", EventCategoryType.SettingEvents, "Judgment reversed for Case {0}", true, 3, EventStatusType.Minimal);

		private SettingEventType(string key, string description, EventCategoryType eventCategory, string format, bool isCaseEvent, int displayOrder, EventStatusType status)
		{
			Description = description;
			EventCategory = eventCategory;
			Format = format;
			IsCaseEvent = isCaseEvent;
			DisplayOrder = displayOrder;
			Status = status;
			Add(key, this);
		}

		public string Description { get; }
		public EventCategoryType EventCategory { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrder { get; }
		// ReSharper disable once MemberCanBePrivate.Global
		public string Format { get; }
		public bool IsCaseEvent { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public EventStatusType Status { get; }

		public string GetSettingEventDescription(string format)
		{
			return string.Format(Format, format);
		}
	}
}