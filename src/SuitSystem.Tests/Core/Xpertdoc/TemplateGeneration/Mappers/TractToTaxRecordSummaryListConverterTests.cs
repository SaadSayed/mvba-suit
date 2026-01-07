using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;

using Case = SuitSystem.Core.Domain.Case;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class TractToTaxRecordSummaryListConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_list_of_Business_Tracts : IntegrationTestBase
		{
			private ITractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter _tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter;
			private List<Tract> _tracts;
			private TaxRecordSource _taxRecordSource;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_tracts = new List<Tract>();

				_tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter = IoCUtility.GetInstance<ITractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter>();
				_taxRecordSource = TaxRecordSource.TractTaxRecordsSourceOnly;
			}

			[Test][Retry(2)]
			public void Should_return_a_list_of_TaxRecordSummaries_with_one_item_for_each_unique_Subjurisdiction_SuitName()
			{
				const string travis = "Travis";
				var subj1 = new Subjurisdiction
				{
					ContractShortName = travis + "1",
					SubjurisdictionCode = "1",
					SuitName = travis + "1"
				};
				var subj2 = new Subjurisdiction
				{
					ContractShortName = travis + "2",
					SubjurisdictionCode = "2",
					SuitName = travis + "2"
				};
				var subj3 = new Subjurisdiction
				{
					ContractShortName = travis + "3",
					SubjurisdictionCode = "3",
					SuitName = travis + "3"
				};
				var subj4 = new Subjurisdiction
				{
					ContractShortName = travis + "4",
					SubjurisdictionCode = "4",
					SuitName = travis + "4"
				};
				var jurisdiction = new Jurisdiction();
				jurisdiction.Subjurisdictions.Add(subj1);
				jurisdiction.Subjurisdictions.Add(subj2);
				jurisdiction.Subjurisdictions.Add(subj3);
				jurisdiction.Subjurisdictions.Add(subj4);

				var tractTaxRecord1 = NewTestObject.TractTaxRecord(
					x => x.Id = 1,
					x => x.Subjurisdiction = subj1
					);
				var tractTaxRecord2 = NewTestObject.TractTaxRecord(
					x => x.Id = 2,
					x => x.Subjurisdiction = subj2
					);
				var tractTaxRecord3 = NewTestObject.TractTaxRecord(
					x => x.Id = 3,
					x => x.Subjurisdiction = subj3
					);
				var tractTaxRecord4 = NewTestObject.TractTaxRecord(
					x => x.Id = 4,
					x => x.Subjurisdiction = subj4
					);
				var tractPropertyAccount1 = NewTestObject.TractPropertyAccount(x => x.Id = 1);
				tractPropertyAccount1.TractTaxRecords.Add(tractTaxRecord1);
				tractPropertyAccount1.TractTaxRecords.Add(tractTaxRecord2);

				var tractPropertyAccount2 = NewTestObject.TractPropertyAccount(x => x.Id = 2);
				tractPropertyAccount2.TractTaxRecords.Add(tractTaxRecord3);
				tractPropertyAccount2.TractTaxRecords.Add(tractTaxRecord4);
				var tract = new Tract();
				tract.TractPropertyAccounts.Add(tractPropertyAccount1);
				tract.TractPropertyAccounts.Add(tractPropertyAccount2);
				_tracts.Add(tract);
				tract.Case = new Case();

				var result =_tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter.Convert(_tracts, _taxRecordSource, 0, null);
				result.Count.ShouldBeEqualTo(4);
			}
		}
	}
}