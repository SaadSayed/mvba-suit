using System;
using System.Linq;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Xpertdoc.Extensions.Domain
{
	public static class CaseExtensions
	{
		public static Tuple<decimal, Notification> GetTitleResearchFees(this Case @case)
		{
			var caseFees = @case.CaseFees
				.Where(x => x.Type == SuitCaseFeeType.TitleResearchFee)
				.Where(x => !x.Paid)
				.ToList();
			var caseFee = caseFees.Sum(x=>x.Amount);
			return new Tuple<decimal, Notification>(caseFee, Notification.Empty);
		}
	}
}