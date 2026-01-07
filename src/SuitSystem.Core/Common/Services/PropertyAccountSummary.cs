using System;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Common.Services
{
	[Serializable]
	public class PropertyAccountSummary
	{
		public string AccountNumber { get; set; }
		public Address Address { get; set; }
		public string BankruptcyNumber { get; set; }
		public decimal BaseTax { get; set; }
		public string CauseNumber { get; set; }
		public string Comments { get; set; }
		/// <summary>
		/// potentially null on very old accounts kept for historical purposes
		/// </summary>
		public DateTime? DataLoadDate { get; set; }

		public string EnterprisePropertyAccountId
		{
			get => PropertyAccount.TryCreateEnterprisePropertyAccountId(JurisdictionKey, AccountNumber);
			// ReSharper disable once ValueParameterNotUsed
			set { }
		}

		public string GeoNumber { get; set; }
		public string Holds { get; set; }
		public DateTime? JudgmentDate { get; set; }
		public string JurisdictionKey { get; set; }
		public string LegalDescription { get; set; }
		public string Name { get; set; }
		public decimal TotalDue { get; set; }
		public string YearsDue { get; set; }
	}
}