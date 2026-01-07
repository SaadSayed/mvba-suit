using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapSaleCourtTypesTests
	{
		[TestFixture]
		public class When_asked_to_map_Court_types_for_a_list_of_cases
		{
			private MapSaleCourtTypes _mapSaleCourtTypes;
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private Target _target;

			[SetUp]
			public void BeforeEachTest()
			{
				_mapSaleCourtTypes = new MapSaleCourtTypes();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				                	{
										Tracts = new List<Tract>(),
				                		DocumentType = DocumentType.NoticeOfSale
				                	};
				_target = new Target();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_no_court_type__should_throw_an_exception()
			{
				Test.Given(_mapSaleCourtTypes)
					.When(Asked_to_map_court_types)
					.With(Case_with_no_court_type)
					.ShouldThrowException<TemplateGenerationException>()
					.Verify();
			}
			
			[Test][Retry(2)]
			public void Given_multiple_cases_with_one_court_type__should_return_one_court_type()
			{
				Test.Given(_mapSaleCourtTypes)
					.When(Asked_to_map_court_types)
					.With(Multiple_cases_with_one_court_type)
					.Should(Return_one_court_type)
					.Verify();
			}
			
			[Test][Retry(2)]
			public void Given_multiple_cases_with_two_court_types__should_return_two_court_types()
			{
				Test.Given(_mapSaleCourtTypes)
					.When(Asked_to_map_court_types)
					.With(Multiple_cases_with_two_court_types)
					.Should(Return_two_court_types)
					.Verify();
			}

			private void Multiple_cases_with_one_court_type()
			{
				var tracts = new List<Tract>
				{
					new Tract
					{
						Id = 1,
						AccountNumber = "A1234",
						Case = new Case
						{
							Id = 1,
							FilingCourtType = CourtType.District
						}
					},
					new Tract
					{
						Id = 2,
						AccountNumber = "A2345",
						Case = new Case
						{
							Id = 2,
							FilingCourtType = CourtType.District
						}
					}
				};

				_selectedData.Tracts = tracts;
			}

			private void Multiple_cases_with_two_court_types()
			{
				var tracts = new List<Tract>
				{
					new Tract
					{
						Id = 1,
						AccountNumber = "A1234",
						Case = new Case
						{
							Id = 1,
							FilingCourtType = CourtType.District
						}
					},
					new Tract
					{
						Id = 2,
						AccountNumber = "A2345",
						Case = new Case
						{
							Id = 2,
							FilingCourtType = CourtType.CountyCourtAtLaw
						}
					}
				};

				_selectedData.Tracts = tracts;
			}

			private void Asked_to_map_court_types()
			{
				_mapSaleCourtTypes.MapTo(_target, _templateData, _selectedData);
			}

			private void Case_with_no_court_type()
			{
				var tracts = new List<Tract>
				{
					new Tract
					{
						Id = 1,
						Case = new Case()
					}
				};

				_selectedData.Tracts = tracts;
			}

			private void Return_one_court_type()
			{
				_target.CourtTypes.ShouldBeEqualTo(CourtType.District.Description);
			}

			private void Return_two_court_types()
			{
				_target.CourtTypes.ShouldBeEqualTo(new[] { CourtType.District.Description, CourtType.CountyCourtAtLaw.Description}.CombineAsEnglishSentence() );
			}

			public class Target : IHaveSaleCourtTypes
			{
				public string CourtTypes { get; set; }
			}
		}
	}
}