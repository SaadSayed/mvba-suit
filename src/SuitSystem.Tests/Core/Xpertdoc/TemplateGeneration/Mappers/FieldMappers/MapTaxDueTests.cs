using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using Rhino.Mocks;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Case = SuitSystem.Core.Domain.Case;
using Defendant = SuitSystem.Core.Domain.Defendant;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapTaxDueTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapTaxDue _mapper;
			private SelectedData _selectedData;
			private Target _target;
			private TaxRecordSource _taxRecordSource;
			private TemplateData _templateData;
			private ITractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter _tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter;

			[SetUp]
			public void BeforeEachTest()
			{
				_target = new Target();
				_templateData = new TemplateData
					                {
						                TaxCalculationMonth = new Month(1, "January")
					                };
				_selectedData = new SelectedData
					                {
						                Case = new Case(),
						                Defendants = new List<Defendant>(),
						                DocumentType = DocumentType.Petition
					                };

				var mocker = new RhinoAutoMocker<MapTaxDue>();
				_tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter = mocker.Get<ITractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter>();
				_mapper = mocker.ClassUnderTest;
				_taxRecordSource = TaxRecordSource.TractTaxRecordsSourceOnly;

				_tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter.Expect(x => x.Convert(Arg<IList<Tract>>.List.ContainsAll(_selectedData.Case.Tracts), Arg<TaxRecordSource>.Is.Equal(_taxRecordSource), Arg<int?>.Is.Equal(_templateData.TaxYearToBeExcluded), Arg<DocumentType>.Is.Anything))
					.Return(new List<PlaintiffTaxRecordSummaryModelForTemplates>
					                                                                                                                                                                                                                                                 {
						                                                                                                                                                                                                                                                 new PlaintiffTaxRecordSummaryModelForTemplates
							                                                                                                                                                                                                                                                 {
								                                                                                                                                                                                                                                                 TotalAmountDue = 1.001m
							                                                                                                                                                                                                                                                 }
					                                                                                                                                                                                                                                                 });
			}

			[TearDown]
			public void AfterEachTest()
			{
				_tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter.VerifyAllExpectations();
			}

			[Test][Retry(2)]
			public void Given_total_base_total_due()
			{
				var tract = NewTestObject.Tract();
				var tractPropertyAccount = NewTestObject.TractPropertyAccount();
				tractPropertyAccount.TractTaxRecords.Add(NewTestObject.TractTaxRecord(x => x.BaseTax = 50));
				tract.TractPropertyAccounts.Add(tractPropertyAccount);
				_selectedData.Case.Tracts.Add(tract);

				var expected = TotalBaseTaxGenerator.GetTotalBaseTax(_selectedData.Case.ActiveTracts, _templateData.TaxYearToBeExcluded, _taxRecordSource);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.TotalBaseTaxDue.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given_total_tax_due()
			{
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.TotalTaxDue.ShouldBeEqualTo(1.01m);
			}

			public class Target : IHaveTaxDue
			{
				public decimal TotalTaxDueThirdMonth { get; set; }
				public decimal TotalBaseTaxDue { get; set; }
				public decimal TotalTaxDue { get; set; }
				public decimal TotalTaxDueNext { get; set; }
			}
		}
	}
}