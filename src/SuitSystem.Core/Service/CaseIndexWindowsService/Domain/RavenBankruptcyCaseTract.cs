using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[DomainEntityUIDescription("Bankruptcy Case Tract")]
	[RavenDbCollectionName("BankruptcyCaseTract")]
	public class RavenBankruptcyCaseTract : IDisplayOrder, IHaveStringId
	{
		public int TractId { get; set; }
		public int BankruptcyCaseId { get; set; }

		public string Id => GetRavenId(TractId).ToFullyQualifiedRavenDbId<RavenBankruptcyCaseTract>();

        [NotNull]
		public static string GetRavenId(int tractId)
		{
			return tractId.ToString();
		}

        [NotNull]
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

        [NotNull]
		public string TractPropertyAccountAccountNumbers
		{
			get
			{
				var distinctAccountNumbers = PropertyAccounts
					.SelectMany(x =>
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

        [NotNull]
		public string TractAssessedNames
		{
			get
			{
				var assessedNames = new[] { AssessedName }.Where(x => !string.IsNullOrEmpty(x));
				var allInfo = assessedNames
					.SelectMany(x => new[] { x, x.RemoveSymbols() })
					.Distinct();

				return string.Join(" ", allInfo);
			}
		}

        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string AccountNumber { get; set; } = null;
        [CanBeNull]
		public string AssessedName { get; set; }
        [CanBeNull]
        public string LegalDescription { get; set; }
        [NotNull]
        public RavenBankruptcyTractPropertyAccount[] PropertyAccounts { get; set; } = {};
        [CanBeNull]
        public Address SitusAddress { get; set; }
		public int DisplayOrderNumber { get; set; }
		public bool Inactive { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public PropertyAccountType AccountType { get; set; }
		public decimal BaseTax { get; set; }
        [NotNull]
        public int[] YearsDue { get; set; } = {};
        [NotNull]
        public int[] ClaimYearsDue { get; set; } = {};
    }
}