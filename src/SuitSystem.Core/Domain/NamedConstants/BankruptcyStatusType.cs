using System;
using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class BankruptcyStatusType : NamedConstant<BankruptcyStatusType>
	{
		public static readonly BankruptcyStatusType Closed = new BankruptcyStatusType("closed", "Bankruptcy Closed", "Closed", 5, 9, (e, f) => "Bankruptcy Closed", true);
		public static readonly BankruptcyStatusType Discharged = new BankruptcyStatusType("discharged", "Bankruptcy Discharged", "Discharged", 3, 7, (e, f) => "Debtor Discharged", true);
		public static readonly BankruptcyStatusType Dismissed = new BankruptcyStatusType("dismissed", "Bankruptcy Dismissed", "Dismissed", 4, 5, (e, f) => "Bankruptcy Dismissed", true);
		[DefaultKey]
		public static readonly BankruptcyStatusType Pending = new BankruptcyStatusType("pending", "Bankruptcy Pending", "Pending", 1, 1, (e, f) => e is null || e == f ? "Bankruptcy Filed" : "Bankruptcy Reinstated", true);
		public static readonly BankruptcyStatusType PlanConfirmed = new BankruptcyStatusType("planconfirmed", "Plan Confirmed", "Plan Confirmed", 2, 3, (e, f) => "Plan Confirmed", false);

		private BankruptcyStatusType(string key, string description, string searchDescription, int displayOrderNumber, int statisticDisplayOrderNumber, Func<DateTime?, DateTime?, string> getHistoryDescription, bool sendLastAction)
		{
			Description = description;
			SearchDescription = searchDescription;
			DisplayOrderNumber = displayOrderNumber;
			StatisticDisplayOrderNumber = statisticDisplayOrderNumber;
			GetHistoryDescription = getHistoryDescription;
			SendLastAction = sendLastAction;
			var description1 = GetHistoryDescription(null, null);
			Add(description1, this);
			var description2 = getHistoryDescription(new DateTime(2012, 4, 17), null);
			if (description2 != description1)
			{
				Add(description2, this);
			}
			if (description != description1 && description != description2)
			{
				Add(description, this); // bankruptcy pending
			}

			Add(key, this);
		}

		public string SearchDescription { get; }

		public static IEnumerable<string> GetAllDescriptions()
		{
			var all = GetAll().ToList();
			var descriptions = new HashSet<string>(all.Select(x => x.Description));
			foreach (var status in all)
			{
				descriptions.Add(status.GetHistoryDescription(null, null));
				descriptions.Add(status.GetHistoryDescription(new DateTime(2014, 8, 29), null));
			}
			return descriptions;
		}

		public string Description { get; }
		public int DisplayOrderNumber { get; }

		public Func<DateTime?, DateTime?, string> GetHistoryDescription { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool SendLastAction { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int StatisticDisplayOrderNumber { get; }
	}
}