using System;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Common.Messaging.Enterprise.Messages
{
	public class LastAction
	{
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string BankruptcyCaseNumber { get; set; }
		public int? BankruptcyThruYear { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string CauseNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public DateTime CreateDate { get; set; }
		public string JurisdictionKey { get; set; }
		public string AccountNumber { get; set; }
		public string Event { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public DateTime? EventDate { get; set; }
		public bool IsBankruptcyEvent { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public DateTime? JudgmentDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int? JudgmentFromYear { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int? JudgmentToYear { get; set; }
		public string User { get; set; }

		public string EnterprisePropertyAccountId
		{
			get => PropertyAccount.TryCreateEnterprisePropertyAccountId(JurisdictionKey, AccountNumber);
			// ReSharper disable once ValueParameterNotUsed
			set { }
		}
	}
}