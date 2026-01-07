using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Case = SuitSystem.Core.Domain.Case;
using Defendant = SuitSystem.Core.Domain.Defendant;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapNameAddressesTests
	{
		[UsedImplicitly]
		public class When_asked_to_map_name_addresses_defendants
		{
			[TestFixture]
			public class Given_CourtCostJudgment_and_both_Personal_Liability_and_non_Personal_Liability_defendants : IntegrationTestBase
			{
				private List<NameAddressModelForTemplates> _expected;
				private MapNameAddresses _mapper;
				private SelectedData _selectedData;
				private Target _target;
				private TemplateData _templateData;

				[Test][Retry(2)]
				public void Should_map_only_the_active_Personal_Liability_defendants()
				{
					_mapper.MapTo(_target, _templateData, _selectedData);
					_target.NameAddresses.Select(x => x.Name).ToList().ShouldContainAll(_expected.Select(x => x.Name));
				}

				protected override void Before_Each_Test()
				{
					_target = new Target();
					_templateData = new TemplateData
					                {
						                TaxCalculationMonth = new Month(8, "August"),
						                TaxCalculationYear = 2010
					                };
					_selectedData = new SelectedData
					{
						Case = new Case
						{
							JudgmentType = JudgmentType.CourtCostsJudgment
						},
						Defendants = new List<Defendant>(),
						DocumentType = DocumentType.Petition,
						CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>())
					};

					_mapper = IoCUtility.GetInstance<MapNameAddresses>();

					_selectedData.Case.Defendants.Add(new Defendant
					                                  {
						                                  Id = 1,
						                                  Name = "Bob Personal Active",
						                                  DefendantType = SuitDefendantType.Individual,
						                                  ServiceType = ServiceType.PersonalService,
						                                  ServicePartyType = ServicePartyType.Attorney,
						                                  Capacity = Capacity.PersonalLiability,
						                                  Inactive = false
					                                  });
					_selectedData.Case.Defendants.Add(new Defendant
					                                  {
						                                  Id = 2,
						                                  Name = "Bob Personal Inactive",
						                                  DefendantType = SuitDefendantType.Individual,
						                                  ServiceType = ServiceType.PersonalService,
						                                  Capacity = Capacity.PersonalLiability,
						                                  ServicePartyType = ServicePartyType.Attorney,
						                                  Inactive = true
					                                  });
					_selectedData.Case.Defendants.Add(new Defendant
					                                  {
						                                  Id = 3,
						                                  Name = "John No Personal Active",
						                                  DefendantType = SuitDefendantType.Individual,
						                                  ServiceType = ServiceType.PersonalService,
						                                  Capacity = Capacity.NoPersonalLiability,
						                                  ServicePartyType = ServicePartyType.Attorney,
						                                  Inactive = false
					                                  });

					_selectedData.Defendants = _selectedData.Case.Defendants.ToList();

					_selectedData.Defendants.ForEach(_selectedData.Case.Defendants.Add);

					_expected = _selectedData.Defendants
						.Where(x => x.Capacity == Capacity.PersonalLiability)
						.Where(x => !x.Inactive)
						.Select(x => new NameAddressModelForTemplates
						             {
							             Name = x.Name
						             })
						.ToList();

					_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				}
			}

			[TestFixture]
			public class Given_Judgment_and_both_active_and_inactive_defendants : IntegrationTestBase
			{
				private List<NameAddressModelForTemplates> _convertedDefendants;
				private MapNameAddresses _mapper;
				private SelectedData _selectedData;
				private Target _target;
				private TemplateData _templateData;

				[Test][Retry(2)]
				public void Should_map_only_the_active_defendants()
				{
					_mapper.MapTo(_target, _templateData, _selectedData);
					_target.NameAddresses.Select(x => x.Name).ToList().ShouldContainAll(_convertedDefendants.Select(x => x.Name));
				}

				protected override void Before_Each_Test()
				{
					_target = new Target();
					_templateData = new TemplateData
					                {
						                TaxCalculationMonth = new Month(8, "August"),
						                TaxCalculationYear = 2010
					                };
					_selectedData = new SelectedData
					                {
						                Case = new Case
						                       {
							                       JudgmentType = JudgmentType.Judgment
						                       },
						                Defendants = new List<Defendant>(),
						                DocumentType = DocumentType.Petition,
										CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>())
					                };

					_mapper = IoCUtility.GetInstance<MapNameAddresses>();

					_selectedData.Case.Defendants.Add(new Defendant
					                                  {
						                                  Id = 1,
						                                  Name = "Bob Personal Active",
						                                  DefendantType = SuitDefendantType.Individual,
						                                  ServiceType = ServiceType.PersonalService,
						                                  ServicePartyType = ServicePartyType.Attorney,
						                                  Capacity = Capacity.PersonalLiability,
						                                  Inactive = false
					                                  });
					_selectedData.Case.Defendants.Add(new Defendant
					                                  {
						                                  Id = 2,
						                                  Name = "Bob Personal Inactive",
						                                  DefendantType = SuitDefendantType.Individual,
						                                  ServiceType = ServiceType.PersonalService,
						                                  Capacity = Capacity.PersonalLiability,
						                                  ServicePartyType = ServicePartyType.Attorney,
						                                  Inactive = true
					                                  });
					_selectedData.Case.Defendants.Add(new Defendant
					                                  {
						                                  Id = 3,
						                                  Name = "John No Personal Active",
						                                  DefendantType = SuitDefendantType.Individual,
						                                  ServiceType = ServiceType.PersonalService,
						                                  Capacity = Capacity.NoPersonalLiability,
						                                  ServicePartyType = ServicePartyType.Attorney,
						                                  Inactive = false
					                                  });

					_selectedData.Defendants = _selectedData.Case.Defendants.ToList();

					_selectedData.Defendants.ForEach(_selectedData.Case.Defendants.Add);

					_convertedDefendants = _selectedData.Defendants
						.Where(x => !x.Inactive)
						.Select(x => new NameAddressModelForTemplates
						             {
							             Name = x.Name
						             })
						.ToList();
					_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _selectedData.Case, _selectedData.DocumentType);

				}
			}

			[TestFixture]
			public class Given_only_inactive_defendants : IntegrationTestBase
			{
				private MapNameAddresses _mapper;
				private SelectedData _selectedData;
				private Target _target;
				private TemplateData _templateData;

				[Test][Retry(2)]
				public void Should_not_map_any_defendants()
				{
					_mapper.MapTo(_target, _templateData, _selectedData);
					_target.NameAddresses.Any().ShouldBeFalse();
				}

				protected override void Before_Each_Test()
				{
					_target = new Target();
					_templateData = new TemplateData
					                {
						                TaxCalculationMonth = new Month(8, "August"),
						                TaxCalculationYear = 2010
					                };
					_selectedData = new SelectedData
					                {
						                Case = new Case(),
						                Defendants = new List<Defendant>(),
						                DocumentType = DocumentType.Petition
					                };

					_mapper = IoCUtility.GetInstance<MapNameAddresses>();

					_selectedData.Case.Defendants.Add(new Defendant
					                                  {
						                                  Id = 2,
						                                  Name = "Bob Personal Inactive",
						                                  DefendantType = SuitDefendantType.Individual,
						                                  ServiceType = ServiceType.PersonalService,
						                                  Capacity = Capacity.PersonalLiability,
						                                  ServicePartyType = ServicePartyType.Attorney,
						                                  Inactive = true
					                                  });
					_selectedData.Case.Defendants.Add(new Defendant
					                                  {
						                                  Id = 3,
						                                  Name = "John No Personal Active",
						                                  DefendantType = SuitDefendantType.Individual,
						                                  ServiceType = ServiceType.PersonalService,
						                                  Capacity = Capacity.NoPersonalLiability,
						                                  ServicePartyType = ServicePartyType.Attorney,
						                                  Inactive = true
					                                  });

					_selectedData.Defendants = _selectedData.Case.Defendants.ToList();
				}
			}

			public class Target : IHaveNameAddress
			{
				public IList<NameAddressModelForTemplates> NameAddresses { get; set; }
			}
		}
	}
}