using System;
using System.Collections.Generic;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{
	public interface IHaveInfoToCalculateTaxes
	{
        string AccountNumber { get; }
		[NotNull]
		List<TaxRecord> TaxRecords { get; }
		bool HasCauseNumber { get; }
		string PropertyType { get; }
		DateTime? GetJudgmentDate();
	}

	public interface IBTotalsPropertyAccount : IHaveInfoToCalculateTaxes
	{
		[CanBeNull]
        List<PropertyAccountHold> Holds { get; }
		string GetBankruptcyCaseNumber();
		string GetSuitCauseNumber();

		Owner MvbaOwner { get; }
		Owner TaxRollOwner { get; }
	}
}