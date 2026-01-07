using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Core.Xpertdoc.TemplateGeneration.Converters
{
	[UsedImplicitly]
	public class TaxRecordListToTaxRecordSummaryListConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_list_of_Business_TaxRecords : SubcutaneousIntegrationTestBase
		{
			private ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList _taxRecordListToTaxRecordSummaryListConverter;
			private IList<IConvertibleToTaxRecordDto> _tractTaxRecords;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_tractTaxRecords = new List<IConvertibleToTaxRecordDto>();

				_taxRecordListToTaxRecordSummaryListConverter = IoCUtility.GetInstance<ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList>();
			}

			[Test][Retry(2)]
			public void Given_tax_records_with_different_Subjurisdictions_with_different_entities()
			{
				const string travis = "Travis";
				const string williamson = "Williamson";
				var roundrock = new Entity
					{
						ContractLongName = "Round Rock",
						EntityCode = "RR"
					};
				var austin = new Entity
					{
						ContractLongName = "Austin",
						EntityCode = "Aus"
					};
				_tractTaxRecords = new List<IConvertibleToTaxRecordDto>
					{
						new TractTaxRecord
							{
								Subjurisdiction = new Subjurisdiction
									{
										SuitName = travis,
										Entity = austin
									}
							},
						new TractTaxRecord
							{
								Subjurisdiction = new Subjurisdiction
									{
										SuitName = williamson,
										Entity = roundrock
									}
							}
					};

				var result = _taxRecordListToTaxRecordSummaryListConverter.Convert(_tractTaxRecords);
				result.Count.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_tax_records_with_different_Subjurisdictions_with_the_same_entity()
			{
				const string travis = "Travis";
				const string williamson = "Williamson";
				var entity = new Entity
					{
						ContractLongName = "Austin"
					};
				_tractTaxRecords = new List<IConvertibleToTaxRecordDto>
					{
						new TractTaxRecord
							{
								Subjurisdiction = new Subjurisdiction
									{
										SuitName = travis,
										Entity = entity
									}
							},
						new TractTaxRecord
							{
								Subjurisdiction = new Subjurisdiction
									{
										SuitName = williamson,
										Entity = entity
									}
							}
					};

				var result = _taxRecordListToTaxRecordSummaryListConverter.Convert(_tractTaxRecords);
				result.Count.ShouldBeEqualTo(_tractTaxRecords.GroupBy(x => x.Subjurisdiction.Entity).Count());
			}

			[Test][Retry(2)]
			public void Given_tax_records_with_different_Subjurisdictions_without_an_entity()
			{
				const string travis = "Travis";
				const string williamson = "Williamson";
				_tractTaxRecords = new IConvertibleToTaxRecordDto[]
					{
						new TractTaxRecord
							{
								Subjurisdiction = new Subjurisdiction
									{
										SuitName = travis
									}
							},
						new TractTaxRecord
							{
								Subjurisdiction = new Subjurisdiction
									{
										SuitName = williamson
									}
							}
					};

				var result = _taxRecordListToTaxRecordSummaryListConverter.Convert(_tractTaxRecords);
				result.Count.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_tax_records_with_the_same_Subjurisdiction_without_an_entity()
			{
				const string travis = "Travis";
				_tractTaxRecords = new IConvertibleToTaxRecordDto[]
					{
						new TractTaxRecord
							{
								Subjurisdiction = new Subjurisdiction
									{
										SuitName = travis
									}
							},
						new TractTaxRecord
							{
								Subjurisdiction = new Subjurisdiction
									{
										SuitName = travis
									}
							}
					};

				var result = _taxRecordListToTaxRecordSummaryListConverter.Convert(_tractTaxRecords);
				result.Count.ShouldBeEqualTo(1);
			}
		}
	}
}