using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapPartiesTests
	{
		[TestFixture]
		public class When_asked_to_map : SubcutaneousIntegrationTestBase
		{
			private MapParties _mapper;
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
					Case = new Case
					{
						SuitType = SuitType.Intervention
					},
					Defendants = new List<Defendant>(),
					DocumentType = DocumentType.Citation,
					CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>())
				};
				_mapper = IoCUtility.GetInstance<MapParties>();
			}
					[Test][Retry(2)]
			public void Given_an_intervention__should_set_PartyType_to_Intervenor()
			{
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.PartyType.ShouldBeEqualTo(SuitType.Intervention.AttorneyFor);
			}

			[Test][Retry(2)]
			public void Given_a_suit__should_set_PartyType_to_Plaintiff()
			{
				_selectedData.Case.SuitType = SuitType.Suit;
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.PartyType.ShouldBeEqualTo(SuitType.Suit.AttorneyFor);
			}

			[Test][Retry(2)]
			public void Given_a_tax_warrant__should_set_PartyType_to_Applicant()
			{
				_selectedData.Case.SuitType = SuitType.TaxWarrant;
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.PartyType.ShouldBeEqualTo(SuitType.TaxWarrant.AttorneyFor);
			}


			public class Target : IHaveParties
			{
				public bool IsSuit { get; set; }
				public bool HasIntervenors { get; set; }
				public bool HasActualIntervenors => ActualIntervenors.Any();
				public bool HasPotentialIntervenors => PotentialIntervenors.Any();
				public IList<string> IntervenorNames => Intervenors.Select(x => x.Name).ToList();
				public IList<string> ActualIntervenorNames => ActualIntervenors.Select(x => x.Name).ToList();
				public IList<string> PotentialIntervenorNames => PotentialIntervenors.Select(x => x.Name).ToList();

				public IList<PartyModelForTemplates> Intervenors { get; set; }
				public IList<PartyModelForTemplates> ActualIntervenors { get; set; }
				public IList<PartyModelForTemplates> PotentialIntervenors { get; set; }
				public IList<PartyModelForTemplates> MvbaIntervenors { get; set; }
				public IList<PartyModelForTemplates> Parties { get; set; }
				public IList<PartyModelForTemplates> PartiesExcludingPotentialIntervenors { get; set; }
				public string PartyType { get; set; }
				public IList<string> PlaintiffNames { get; set; }
				public IList<PartyModelForTemplates> Plaintiffs { get; set; }
				public bool IrsIsAParty { get; set; }
			}
		}
	}
}