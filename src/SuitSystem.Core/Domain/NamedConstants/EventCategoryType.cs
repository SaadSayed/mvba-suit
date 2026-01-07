using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class EventCategoryType : NamedConstant<EventCategoryType>
	{
		public static readonly EventCategoryType BankruptcyCaseEvents = new EventCategoryType("bankruptcycaseevents", "Bankruptcy Case Events");
		public static readonly EventCategoryType CaseEvents = new EventCategoryType("caseevents", "Case Events");
		public static readonly EventCategoryType SaleEvents = new EventCategoryType("saleevents", "Sale Events");
		public static readonly EventCategoryType SettingEvents = new EventCategoryType("settingevents", "Setting Events");
		public static readonly EventCategoryType Documents = new EventCategoryType("documents", "Documents");
		public static readonly EventCategoryType Comments = new EventCategoryType("comments", "Comments");
		public static readonly EventCategoryType All = new EventCategoryType("all", "All");

		private EventCategoryType(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		public string Description { get; }
	}
}