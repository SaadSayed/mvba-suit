using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Persistence
{
	public class BankruptcyLastAction
	{
		public string BankruptcyCaseNumber { get; set; }
		public PropertyAccountHistory PropertyAccountHistory { get; set; }
		public string EnterprisePropertyAccountId { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool SendLastAction { get; set; }
	}
}