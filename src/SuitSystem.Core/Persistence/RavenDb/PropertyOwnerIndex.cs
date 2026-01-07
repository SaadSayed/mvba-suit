using System.Collections.Generic;
using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class PropertyOwnerIndex : AbstractIndexCreationTask<EnterprisePropertyAccount, PropertyOwnerRow>
	{
		public PropertyOwnerIndex()
		{
            Map = propertyAccounts =>
				from propertyAccount in propertyAccounts
				select new PropertyOwnerRow
				{
					Id = propertyAccount.OwnerKey,
					OwnerKey = propertyAccount.OwnerKey,
					OwnerName = propertyAccount.CurrentOwner.Name,
					OwnerAddress = propertyAccount.CurrentOwner.Address,
					HasAnyBankruptcies = propertyAccount.BankruptcyCaseNumberForIndex != null && // *** do not replace != with is check here
					                     propertyAccount.BankruptcyCaseNumberForIndex != "",
					HasAnySuits = propertyAccount.SuitCauseNumberForIndex != null && // *** do not replace != with is check here
					              propertyAccount.SuitCauseNumberForIndex != "",
					HasAnyJudgments = propertyAccount.JudgmentDateForIndex != null, // *** do not replace != with is check here
					HasAnyQuarterPayAccounts = propertyAccount.IsQuarterPayAccount,
					SubjurisdictionKeys = propertyAccount.SubjurisdictionKeys,
					SubjurisdictionKeysWithCurrentWorkingTotalDue = propertyAccount.SubjurisdictionKeysWithCurrentWorkingTotalDue,
					SubjurisdictionKeysWithNextWorkingTotalDue = propertyAccount.SubjurisdictionKeysWithNextWorkingTotalDue,
					SubjurisdictionKeysWithNonZeroCurrentTotalDue = propertyAccount.SubjurisdictionKeysWithNonZeroCurrentTotalDue,
					SubjurisdictionKeysWithCurrentDelinquentTaxes = propertyAccount.SubjurisdictionKeysWithCurrentDelinquentTaxes,
					SubjurisdictionKeysWithNextDelinquentTaxes = propertyAccount.SubjurisdictionKeysWithNextDelinquentTaxes,
					SubjurisdictionKeysWithNonZeroNextTotalDue = propertyAccount.SubjurisdictionKeysWithNonZeroNextTotalDue,
					JurisdictionKeys = new List<string>{propertyAccount.JurisdictionKey},
					PropertyTypes = new List<string> { propertyAccount.PropertyType },
					HoldKeys = propertyAccount.HoldKeys,
					IsCurrentDelinquent = propertyAccount.IsCurrentDelinquent,
					IsNextDelinquent = propertyAccount.IsNextDelinquent,
					YearsDue = propertyAccount.YearsDue,
					RealPropertyTypeYearsDue = propertyAccount.RealPropertyTypeYearsDue,
					PersonalPropertyTypeYearsDue = propertyAccount.PersonalPropertyTypeYearsDue,
					MobileHomePropertyTypeYearsDue = propertyAccount.MobileHomePropertyTypeYearsDue,
					UnknownPropertyTypeYearsDue = propertyAccount.UnknownPropertyTypeYearsDue,
					OtherPropertyTypeYearsDue = propertyAccount.OtherPropertyTypeYearsDue,
					OilPropertyTypeYearsDue = propertyAccount.OilPropertyTypeYearsDue,
					BaseTax = propertyAccount.BaseTax,
					CurrentTotalDue = propertyAccount.CurrentTotalDue,
					CurrentWorkableTotalDue = propertyAccount.CurrentWorkableTotalDue,
					NextTotalDue = propertyAccount.NextTotalDue,
					NextWorkableTotalDue = propertyAccount.NextWorkableTotalDue,
					AccountCount = 1,
					EnterprisePropertyAccountIds = new List<string> { propertyAccount.EnterprisePropertyAccountId },
				};

			Reduce = results => from result in results
								group result by result.OwnerKey
								into g
								let account = g.First()
								select new PropertyOwnerRow
								{
									JurisdictionKeys = g.SelectMany(x=>x.JurisdictionKeys).Distinct().ToList(),
									Id = g.Key,
									OwnerKey = g.Key,
									OwnerName = account.OwnerName,
									OwnerAddress = account.OwnerAddress,
									HasAnyBankruptcies = g.Any(x => x.HasAnyBankruptcies),
									HasAnySuits = g.Any(x => x.HasAnySuits),
									HasAnyJudgments = g.Any(x => x.HasAnyJudgments),
									HasAnyQuarterPayAccounts = g.Any(x => x.HasAnyQuarterPayAccounts),
									SubjurisdictionKeys = g.SelectMany(x => x.SubjurisdictionKeys).Distinct().ToList(),
									SubjurisdictionKeysWithCurrentWorkingTotalDue = g.SelectMany(x => x.SubjurisdictionKeysWithCurrentWorkingTotalDue).Distinct().ToList(),
									SubjurisdictionKeysWithNextWorkingTotalDue = g.SelectMany(x => x.SubjurisdictionKeysWithNextWorkingTotalDue).Distinct().ToList(),
									SubjurisdictionKeysWithNonZeroCurrentTotalDue = g.SelectMany(x => x.SubjurisdictionKeysWithNonZeroCurrentTotalDue).Distinct().ToList(),
									SubjurisdictionKeysWithCurrentDelinquentTaxes = g.SelectMany(x => x.SubjurisdictionKeysWithCurrentDelinquentTaxes).Distinct().ToList(),
									SubjurisdictionKeysWithNextDelinquentTaxes = g.SelectMany(x => x.SubjurisdictionKeysWithNextDelinquentTaxes).Distinct().ToList(),
									SubjurisdictionKeysWithNonZeroNextTotalDue = g.SelectMany(x => x.SubjurisdictionKeysWithNonZeroNextTotalDue).Distinct().ToList(),
									PropertyTypes = g.SelectMany(x => x.PropertyTypes).Distinct().ToList(),
									HoldKeys = g.SelectMany(x => x.HoldKeys).Distinct().ToList(),
									IsCurrentDelinquent = g.Any(x => x.IsCurrentDelinquent),
									IsNextDelinquent = g.Any(x => x.IsNextDelinquent),
									YearsDue = g.SelectMany(x => x.YearsDue).Distinct().ToList(),
									RealPropertyTypeYearsDue = g.SelectMany(x => x.RealPropertyTypeYearsDue).Distinct().ToList(),
									PersonalPropertyTypeYearsDue = g.SelectMany(x => x.PersonalPropertyTypeYearsDue).Distinct().ToList(),
									MobileHomePropertyTypeYearsDue = g.SelectMany(x => x.MobileHomePropertyTypeYearsDue).Distinct().ToList(),
									UnknownPropertyTypeYearsDue = g.SelectMany(x => x.UnknownPropertyTypeYearsDue).Distinct().ToList(),
									OtherPropertyTypeYearsDue = g.SelectMany(x => x.OtherPropertyTypeYearsDue).Distinct().ToList(),
									OilPropertyTypeYearsDue = g.SelectMany(x => x.OilPropertyTypeYearsDue).Distinct().ToList(),
									BaseTax = g.Sum(x => x.BaseTax),
									CurrentTotalDue = g.Sum(x => x.CurrentTotalDue),
									CurrentWorkableTotalDue = g.Sum(x => x.CurrentWorkableTotalDue),
									NextTotalDue = g.Sum(x => x.NextTotalDue),
									NextWorkableTotalDue = g.Sum(x => x.NextWorkableTotalDue),
									AccountCount = g.Sum(x => x.AccountCount),
									EnterprisePropertyAccountIds = g.SelectMany(x => x.EnterprisePropertyAccountIds).ToList(),
								};

            Index(x => x.OwnerAddress, FieldIndexing.No);  // not searched
            Store(x => x.OwnerAddress, FieldStorage.Yes);  // is mapped to display object

            Index(x => x.JurisdictionKeys, FieldIndexing.Search);  // is searched
            Index(x => x.SubjurisdictionKeys, FieldIndexing.Search);        // is searched
			Index(x => x.SubjurisdictionKeysWithCurrentDelinquentTaxes, FieldIndexing.Search); // is searched
			Index(x => x.SubjurisdictionKeysWithCurrentWorkingTotalDue, FieldIndexing.Search); // is searched
			Index(x => x.SubjurisdictionKeysWithNextDelinquentTaxes, FieldIndexing.Search);    // is searched
			Index(x => x.SubjurisdictionKeysWithNextWorkingTotalDue, FieldIndexing.Search);    // is searched
            Index(x => x.SubjurisdictionKeysWithNonZeroCurrentTotalDue, FieldIndexing.Search); // is searched
            Index(x => x.SubjurisdictionKeysWithNonZeroNextTotalDue, FieldIndexing.Search);    // is searched
        }
	}

	public class PropertyOwnerRow : IHaveStringId
	{
		public string Id { get; set; } = "";
        public string OwnerKey { get; set; }
		public int AccountCount { get; set; }
		public Address OwnerAddress { get; set; }
		public string OwnerName { get; set; }
		public bool HasAnyBankruptcies { get; set; }
		public bool HasAnySuits { get; set; }
		public bool HasAnyJudgments { get; set; }
		public bool IsCurrentDelinquent { get; set; }
		public bool IsNextDelinquent { get; set; }
		public decimal BaseTax { get; set; }
		public decimal CurrentTotalDue { get; set; }
		public decimal CurrentWorkableTotalDue { get; set; }
		public decimal NextTotalDue { get; set; }
		public decimal NextWorkableTotalDue { get; set; }
		public bool HasAnyQuarterPayAccounts { get; set; }
		public List<string> PropertyTypes { get; set; }
		public List<string> HoldKeys { get; set; }
		public List<string> SubjurisdictionKeys { get; set; }
		public List<string> SubjurisdictionKeysWithCurrentDelinquentTaxes { get; set; }
		public List<string> SubjurisdictionKeysWithCurrentWorkingTotalDue { get; set; }
		public List<string> SubjurisdictionKeysWithNextWorkingTotalDue { get; set; }
		public List<string> SubjurisdictionKeysWithNonZeroCurrentTotalDue { get; set; }
		public List<string> SubjurisdictionKeysWithNextDelinquentTaxes { get; set; }
		public List<string> SubjurisdictionKeysWithNonZeroNextTotalDue { get; set; }
		public List<int> YearsDue { get; set; }
		public List<int> RealPropertyTypeYearsDue { get; set; }
		public List<int> PersonalPropertyTypeYearsDue { get; set; }
		public List<int> MobileHomePropertyTypeYearsDue { get; set; }
		public List<int> UnknownPropertyTypeYearsDue { get; set; }
		public List<int> OtherPropertyTypeYearsDue { get; set; }
		public List<int> OilPropertyTypeYearsDue { get; set; }
		public List<string> JurisdictionKeys { get; set; }
		public List<string> EnterprisePropertyAccountIds { get; set; }
		public List<EnterprisePropertyAccount> PropertyAccounts { get; set; }
	}
}
