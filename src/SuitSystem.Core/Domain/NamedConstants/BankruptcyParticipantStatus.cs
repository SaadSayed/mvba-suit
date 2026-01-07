using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class BankruptcyParticipantStatus : NamedConstant<BankruptcyParticipantStatus>
	{
		[DefaultKey]
		public static readonly BankruptcyParticipantStatus Active = new BankruptcyParticipantStatus("active", "Active");
		public static readonly BankruptcyParticipantStatus Inactive = new BankruptcyParticipantStatus("inactive", "Inactive");

		private BankruptcyParticipantStatus(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		public string Description { get; }
	}
}