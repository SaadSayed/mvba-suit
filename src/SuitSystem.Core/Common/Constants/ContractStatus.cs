using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Constants
{
	public class ContractStatus : NamedConstant<ContractStatus>
	{
		public static readonly ContractStatus Active = new ContractStatus("active", "Active", true);
		public static readonly ContractStatus Deleted = new ContractStatus("deleted", "Deleted", false);
		public static readonly ContractStatus Expired = new ContractStatus("expired", "Expired", false);
		public static readonly ContractStatus Inactive = new ContractStatus("inactive", "Inactive", false);
		public static readonly ContractStatus Reclassified = new ContractStatus("reclassified", "Reclassified", false);

		private ContractStatus(string key, [NotNull] string description, bool isActive)
		{
			Add(key, this);
			Description = description;
			IsActive = isActive;
		}

		[NotNull]
		public string Description { get; }

		public bool IsActive { get; }
	}
}