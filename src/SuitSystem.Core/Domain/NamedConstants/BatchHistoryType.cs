using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class BatchHistoryType : NamedConstant<BatchHistoryType>
	{
		public static readonly BatchHistoryType AssignedTo = new BatchHistoryType("assignedto", "Assigned To");

		private BatchHistoryType(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }

		public string Details(string fromUser, string toUser)
		{
			if (this == AssignedTo)
			{
				return $"{fromUser} assigned the batch to {toUser}";
			}
			return "";
		}
	}
}