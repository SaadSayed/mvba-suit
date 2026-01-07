using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class PlaintiffTaxRecordSummaryBuilderTests
	{
		[TestFixture]
		public class When_asked_to_convert : IntegrationTestBase
		{

			[Test][Retry(2)]
			public void Given_a_Tract_with_1_inactive_property_account_and_1_active_property_account__should_use_the_info_of_the_Active_property_account()
			{


				const string plaintiffName1 = "bob jones";
				const string plaintiffName2 = "other";
				var builder = IoCUtility.GetInstance<ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList>();
				var @case = new Case();
				@case.Parties.Add(new Party
				{
					ClientType = ClientType.MvbaClient,
					PartyType = SuitCaseEntityType.Plaintiff,
					Name = plaintiffName2,
					DisplayOrderNumber = 1
				});
				@case.Parties.Add(new Party
				{
					ClientType = ClientType.MvbaClient,
					PartyType = SuitCaseEntityType.Plaintiff,
					Name = plaintiffName1,
					DisplayOrderNumber = 2
				});
				var tract = new Tract{Case = @case};

				var inactiveJurisdiction = new Jurisdiction { LetterheadOffice = new Office { MailingAddress = new Address { State = State.Texas } }, PlaintiffLongName = plaintiffName1, IsTaxCollectionJurisdiction = true };
				var inactiveTractPropertyAccount = new TractPropertyAccount { AccountNumber = "a", Inactive = true, Jurisdiction = inactiveJurisdiction };
				inactiveTractPropertyAccount.TractTaxRecords.Add(new TractTaxRecord{TaxYear = 2012, BaseTax = 1000, Subjurisdiction = new Subjurisdiction{ContractShortName = "bob", Jurisdiction = inactiveJurisdiction}});
				tract.TractPropertyAccounts.Add(inactiveTractPropertyAccount);

				var activeJurisdiction = new Jurisdiction { LetterheadOffice = new Office { MailingAddress = new Address { State = State.Tennessee } }, PlaintiffLongName = plaintiffName2, IsTaxCollectionJurisdiction = true };
				var activeTractPropertyAccount = new TractPropertyAccount { AccountNumber = "b", Jurisdiction = activeJurisdiction };
				activeTractPropertyAccount.TractTaxRecords.Add(new TractTaxRecord{TaxYear = 2011, BaseTax = 2000, Subjurisdiction = new Subjurisdiction{Jurisdiction = activeJurisdiction}});
				tract.TractPropertyAccounts.Add(activeTractPropertyAccount);

				var tracts = new List<Tract>
				             {
					             tract
				             };

				var result = builder.Build(tracts, TaxRecordSource.TractTaxRecordsSourceOnly, null, null).ToList();
				result.Count.ShouldBeEqualTo(1);
				result[0].YearsDue.ShouldNotBeEqualTo("2012"); // inactive tract property account date
				result[0].YearsDue.ShouldBeEqualTo("2011"); // active tract property account date
			}
		}
	}
}