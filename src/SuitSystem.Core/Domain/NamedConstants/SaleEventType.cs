using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SaleEventType : NamedConstant<SaleEventType>
	{
		public static readonly SaleEventType Comment = new SaleEventType("comment", "Comment", EventCategoryType.Comments, "{0}", "Comment", false, 4, EventStatusType.Minimal);
		public static readonly SaleEventType DocumentCreated = new SaleEventType("documentcreated", "Created", EventCategoryType.Documents, "{0} Created", "Document Created", false, 1, EventStatusType.Minimal);
		[DefaultKey]
        public static readonly SaleEventType SaleCreated = new SaleEventType("salecreated", "Sale Created", EventCategoryType.SaleEvents, "{0}", "Sale Created", false, 0, EventStatusType.Status);
		public static readonly SaleEventType TractAdded = new SaleEventType("tractadded", "Tract Added", EventCategoryType.SaleEvents, "Tract {0} added to sale", "Tract added to sale", true, 1, EventStatusType.Minimal);
        public static readonly SaleEventType TractBidInTrust = new SaleEventType("tractbidintrust", "Tract Bid in Trust", EventCategoryType.SaleEvents, "Tract {0} is Bid In Trust", "Tract is Bid In Trust", true, 3, EventStatusType.Minimal);
        public static readonly SaleEventType TractReactivated = new SaleEventType("tractreactivated", "Tract Reactivated", EventCategoryType.SaleEvents, "Tract {0} reactivated", "Tract reactivated", true, 3, EventStatusType.Minimal);
		public static readonly SaleEventType TractRemoved = new SaleEventType("tractremoved", "Tract Removed", EventCategoryType.SaleEvents, "Tract {0} removed from sale", "Tract removed from sale", true, 2, EventStatusType.Minimal);
        public static readonly SaleEventType TractSalePending = new SaleEventType("tractsalepending", "Tract Sale Pending", EventCategoryType.SaleEvents, "Tract {0} sale pending", "Tract sale pending", true, 3, EventStatusType.Minimal);
        public static readonly SaleEventType TractSold = new SaleEventType("tractsold", "Tract Sold", EventCategoryType.SaleEvents, "Tract {0} sold", "Tract sold", true, 3, EventStatusType.Minimal);
		public static readonly SaleEventType TractWithdrawn = new SaleEventType("tractwithdrawn", "Tract Withdrawn", EventCategoryType.SaleEvents, "Tract {0} withdrawn from sale", "Tract withdrawn from sale", true, 3, EventStatusType.Minimal);

		private SaleEventType(string key, string description, EventCategoryType eventCategory, string format, string lastActionMessage, bool isTractEvent, int displayOrder, EventStatusType status)
		{
			Description = description;
			EventCategory = eventCategory;
			Format = format;
		    LastActionMessage = lastActionMessage;
		    IsTractEvent = isTractEvent;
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
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string LastActionMessage { get; }
	    public bool IsTractEvent { get; }
	    // ReSharper disable once UnusedAutoPropertyAccessor.Global
	    // ReSharper disable once MemberCanBePrivate.Global
	    public EventStatusType Status { get; }

		public string GetSaleEventDescription(string format)
		{
			return string.Format(Format, format);
		}
	}
}