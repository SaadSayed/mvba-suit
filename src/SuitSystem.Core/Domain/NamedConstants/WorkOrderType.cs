using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class WorkOrderType : NamedConstant<WorkOrderType>
	{
        [DefaultKey]
		public static readonly WorkOrderType DelinquentNotice = new WorkOrderType("DelinquentNotice", "Delinquent Notice", 1);
		public static readonly WorkOrderType UpdateOnly = new WorkOrderType("UpdateOnly", "Update Only", 2);
		public static readonly WorkOrderType DefaultPayout = new WorkOrderType("DefaultPayout", "Default Payout", 3);

		private WorkOrderType(string databaseKey, string description, int displayOrderNumber)
		{
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			Add(description, this);
			Add(databaseKey, this);
		}

		public string Description { get; }
		public int DisplayOrderNumber { get; }
	}
}