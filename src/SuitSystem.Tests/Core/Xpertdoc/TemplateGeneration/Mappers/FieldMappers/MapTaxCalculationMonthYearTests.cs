using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapTaxCalculationMonthYearTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapTaxCalculationMonthYear _mapper;
			private Target _target;
			private TemplateData _templateData;
			private SelectedData _selectedData;

			[SetUp]
			public void BeforeEachTest()
			{
				_target = new Target();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case(),
					Defendants = new List<Defendant>()
				};
				var mocker = new RhinoAutoMocker<MapTaxCalculationMonthYear>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_case_that_has_tax_calculation_month_year()
			{
				_templateData.TaxCalculationMonth = new Month(4, "April");
				_templateData.TaxCalculationYear = 2010;
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.TaxCalculationMonthYear.ShouldBeEqualTo(_templateData.TaxCalculationMonthYear);
			}

			public class Target : IHaveTaxCalculationMonthYear
			{
				public string TaxCalculationMonthYear { get; set; }
			}
		}
	}
}