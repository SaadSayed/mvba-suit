using System.Linq;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[DomainEntityUIDescription("Suit Case Tract")]
	[RavenDbCollectionName("SuitCaseTract")]
	public class RavenSuitCaseTract : IDisplayOrder, IHaveStringId
	{
		public int TractId { get; set; }
		public int SuitCaseId { get; set; }

		public string Id => GetRavenId(TractId).ToFullyQualifiedRavenDbId<RavenSuitCaseTract>();

		public static string GetRavenId(int tractId)
		{
			return tractId.ToString();
		}

		public string TractAccountNumbers
		{
			get
			{
				var distinctAccountNumbers = new[]
					{
						AccountNumber,
						AccountNumber.RemoveSymbols(),
						AccountNumber.RemoveLeadingAlphaZeroes(),
						AccountNumber.RemoveLeadingAlphaZeroes().RemoveSymbols(),
					}
					.Distinct();
				return string.Join(" ", distinctAccountNumbers);
			}
		}

		public string TractPropertyAccountAccountNumbers
		{
			get
			{
				var distinctAccountNumbers = PropertyAccounts
					.SelectMany(x=>
						new[]
						{
							x.AccountNumber,
							x.AccountNumber.RemoveSymbols(),
							x.AccountNumber.RemoveLeadingAlphaZeroes(),
							x.AccountNumber.RemoveLeadingAlphaZeroes().RemoveSymbols(),
						})
					.Distinct();
				return string.Join(" ", distinctAccountNumbers);
			}
		}

		public string TractAssessedNames
		{
			get
			{
				var assessedNames = new[]{AssessedName}.Where(x => !string.IsNullOrEmpty(x));
				var allInfo = assessedNames
					.SelectMany(x => new[] { x, x.RemoveSymbols() })
					.Distinct();

				return string.Join(" ", allInfo);
			}
		}

		public string AccountNumber { get; set; }
		public decimal BaseTax { get; set; }
		public string AssessedName { get; set; }
		public string DeedReference { get; set; }
		public int[] DefendantIds { get; set; }
		public int DisplayOrderNumber { get; set; }
		public bool Inactive { get; set; }
		public string LegalDescription { get; set; }
		public RavenSuitTractPropertyAccount[] PropertyAccounts { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public RavenSuitTractCoPlaintiff[] CoPlaintiffs { get; set; }
		public Address SitusAddress { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public PropertyAccountType AccountType { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public decimal MarketValue { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public MobileHomeLienType MobileHomeLienType { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string MobileHomeNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public RavenNonMvbaClient[] NonMvbaClients { get; set; }

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public decimal JudgmentTotalDue { get; set; }
	}
}