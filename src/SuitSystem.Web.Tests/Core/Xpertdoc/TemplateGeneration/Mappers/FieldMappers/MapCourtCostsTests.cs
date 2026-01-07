using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapCourtCostsTests
	{
		[TestFixture]
		public class When_asked_to_map : SubcutaneousIntegrationTestBase
		{
			private MapCourtCosts _mapper;
			private Target _target;
			private TemplateData _templateData;
			private SelectedData _selectedData;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();


				_target = new Target();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					Case = new Case(),
					Defendants = new List<Defendant>()
				};

				_mapper = IoCUtility.GetInstance<MapCourtCosts>();
			}


			[Test][Retry(2)]
			public void Should_return_with_CourtCostsWithTitleResearchExpenses__2_98__given_title_research_fee_is__0_98__and_court_cost_is__2_00()
			{
				_selectedData.Case.CaseFees.Add(new CaseFee{Amount = 2, Type = SuitCaseFeeType.CourtCosts});
				_selectedData.Case.CaseFees.Add(new CaseFee{Amount = .98m, Type = SuitCaseFeeType.TitleResearchFee});
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.CourtCostsWithTitleResearchExpenses.ShouldBeEqualTo("$2.98");
			}

			[Test][Retry(2)]
			public void Should_return_with_CourtCosts__2_00__given_title_research_fee_is__0_00__and_court_cost_is__2_00()
			{
				_selectedData.Case.CaseFees.Add(new CaseFee { Amount = 2, Type = SuitCaseFeeType.CourtCosts });
				_selectedData.Case.CaseFees.Add(new CaseFee { Amount = 0, Type = SuitCaseFeeType.TitleResearchFee });

				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.CourtCosts.ShouldBeEqualTo("$2.00");
			}

			[Test][Retry(2)]
			public void Should_return_with_CourtCosts__2_00__given_title_research_fee_is__0_98__and_court_cost_is__2_00()
			{
				_selectedData.Case.CaseFees.Add(new CaseFee { Amount = 2, Type = SuitCaseFeeType.CourtCosts });
				_selectedData.Case.CaseFees.Add(new CaseFee { Amount = .98m, Type = SuitCaseFeeType.TitleResearchFee });

				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.CourtCosts.ShouldBeEqualTo("$2.00");
			}

			[Test][Retry(2)]
			public void Should_return_with_HasTitleResearchExpenses_set_to_false_if_there_are_no_title_research_fees()
			{
				_selectedData.Case.CaseFees.Add(new CaseFee { Amount = 0, Type = SuitCaseFeeType.CourtCosts });
				_selectedData.Case.CaseFees.Add(new CaseFee { Amount = 0, Type = SuitCaseFeeType.TitleResearchFee });

				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasTitleResearchExpenses.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_with_HasTitleResearchExpenses_set_to_true_if_there_are_title_research_fees()
			{
				_selectedData.Case.CaseFees.Add(new CaseFee { Amount = 0, Type = SuitCaseFeeType.CourtCosts });
				_selectedData.Case.CaseFees.Add(new CaseFee { Amount = 1m, Type = SuitCaseFeeType.TitleResearchFee });

				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasTitleResearchExpenses.ShouldBeTrue();
			}

			public class Target : IHaveCourtCosts
			{
				public string CourtCosts { get; set; }
				public bool HasCourtCosts { get; set; }
				public string TitleResearchExpenses { get; set; }
				public bool HasTitleResearchExpenses { get; set; }
				public string CourtCostsWithTitleResearchExpenses { get; set; }
			}
		}
	}
}