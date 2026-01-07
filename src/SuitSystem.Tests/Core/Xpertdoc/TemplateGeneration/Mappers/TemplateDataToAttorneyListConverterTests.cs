using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Case = SuitSystem.Core.Domain.Case;
using Defendant = SuitSystem.Core.Domain.Defendant;
using Party = SuitSystem.Core.Domain.Party;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class TemplateDataToAttorneyListConverterTests
	{
		[TestFixture]
		public class When_asked_to_GetDefendantName
		{
			[Test][Retry(2)]
			public void Given_Judgment_category_document_type_and_defendant_type_corporation__should_not_include_the_defendant_type()
			{
				var defendant = new Defendant
				{
					Name = "Elgin Fertilizer Company",
					DefendantType = SuitDefendantType.Corporation
				};
				foreach (var documentType in DocumentType.GetAll().Where(x => x.Category == DocumentCategory.Judgments))
				{
					var defendantName = CaseAttorneyLookup.GetDefendantName(documentType, defendant);
					defendantName.ShouldBeEqualTo(defendant.Name);
				}
			}
			[Test][Retry(2)]
			public void Given_Judgment_category_document_type_and_defendant_type_federal_government__should_include_the_defendant_type()
			{
				var defendant = new Defendant
				{
					Name = "Internal Revenue Service",
					DefendantType = SuitDefendantType.FederalGovernment
				};
				foreach (var documentType in DocumentType.GetAll().Where(x => x.Category == DocumentCategory.Judgments))
				{
					var defendantName = CaseAttorneyLookup.GetDefendantName(documentType, defendant);
					defendantName.ShouldBeEqualTo("The United States of America, through its agency and instrumentality, the Internal Revenue Service");
				}
			}
			[Test][Retry(2)]
			public void Given_non_Judgment_category_document_type_and_defendant_with_alias__should_not_include_the_alias()
			{
				var defendant = new Defendant
				{
					Name = "Bob",
					Alias = "Snow white"
				};
				foreach (var documentType in DocumentType.GetAll().Where(x => x.Category != DocumentCategory.Judgments))
				{
					var defendantName = CaseAttorneyLookup.GetDefendantName(documentType, defendant);
					defendantName.ShouldBeEqualTo(defendant.Name);
				}
			}
			[Test][Retry(2)]
			public void Given_a_Judgment_category_document_type_and_defendant_with_alias__should_include_the_alias()
			{
				var defendant = new Defendant
				{
					Name = "Bob",
					Alias = "Snow white"
				};
				foreach (var documentType in DocumentType.GetAll().Where(x => x.Category == DocumentCategory.Judgments))
				{
					var defendantName = CaseAttorneyLookup.GetDefendantName(documentType, defendant);
					defendantName.ShouldBeEqualTo(defendant.GetNameWithAlias());
				}
			}
		}

		[TestFixture]
		public class When_asked_to_convert_a_TemplateData_to_a_list_of_attorneys : IntegrationTestBase
		{
			private Defendant _adLitemDefendant;
			private List<AttorneyModelForTemplates> _attorneys;
			private Case _case;
			private CaseAttorneyLookup _converter;
			private Defendant _disclaimerDefendant;
			private Party _intervenor;
			private Defendant _noPersonalLiabilityGeneralDenialDefendant;
			private Defendant _personalLiabilityGeneralDenialDefendant;
			private Party _plaintiff;
			private SelectedData _selectedData;
			private TemplateData _templateData;

			[Test][Retry(2)]
			public void Given_signing_attorney_intervenor_attorney_adLitem_attorney_and_defendant_attorney()
			{
				Test.Given(_converter)
					.When(Asked_to_get_a_distinct_list_of_attorneys)
					.With(Signing_attorney)
					.With(Intervenor_with_attorney)
					.With(Multiple_defendants_with_one_general_denial_attorney_one_disclaimer_attorney_and_one_adLitem_attorney)
					.Should(Return_attorneys_in_the_right_order)
					.Verify();
			}

			private void Asked_to_get_a_distinct_list_of_attorneys()
			{
				_converter.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _case, _selectedData.DocumentType);
				_attorneys = _converter.GetAllAttorneysInOrder();
			}

			protected override void Before_Each_Test()
			{
				_converter = IoCUtility.GetInstance<CaseAttorneyLookup>();

				_case = new Case
				        {
					        SuitType = SuitType.Suit
				        };
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				                {
					                DocumentType = DocumentType.Citation,
					                Case = _case
				                };
			}

			private void Intervenor_with_attorney()
			{
				var externalAttorney = new NonMvbaAttorney
				                       {
					                       Name = "EA",
					                       BarNumber = "B1234",
					                       FirmName = "FreeBirds"
				                       };
				_intervenor = new Party
				              {
					              Id = 1,
					              Name = "John Doe",
					              ClientType = ClientType.NonMvbaClient,
					              PartyType = SuitCaseEntityType.Intervenor,
					              ExternalAttorney = externalAttorney,
								  InterventionWasFiled = true
				              };
				_case.Parties.Add(_intervenor);
				_templateData.NonMvbaClientAttorneys.Add(externalAttorney.BarNumber);
			}

			private void Multiple_defendants_with_one_general_denial_attorney_one_disclaimer_attorney_and_one_adLitem_attorney()
			{
				_adLitemDefendant = new Defendant
				                    {
					                    Id = 1,
					                    Name = "Defendant1",
					                    ServiceType = ServiceType.CitationByPosting,
					                    Capacity = Capacity.NoPersonalLiability
				                    };
				var adLitemDefendantAttorney = new NonMvbaAttorney
				                               {
					                               Name = "ALA",
					                               BarNumber = "B4536",
					                               FirmName = "Freebirds"
				                               };
				var adLitemAnswer = new Answer
				                    {
					                    Id = 1,
					                    AnswerType = AnswerType.AdLitem,
					                    AnswerDate = new DateTime(2010, 2, 1),
					                    Attorney = adLitemDefendantAttorney
				                    };
				adLitemAnswer.Defendants.Add(_adLitemDefendant);
				_adLitemDefendant.Answers.Add(adLitemAnswer);
				_case.Defendants.Add(_adLitemDefendant);
				_case.Answers.Add(adLitemAnswer);
				_templateData.AdLitemAttorney = adLitemDefendantAttorney.BarNumber;

				// -------- 2

				_disclaimerDefendant = new Defendant
				                       {
					                       Id = 2,
					                       Name = "Defendant2",
					                       Capacity = Capacity.PersonalLiability
				                       };
				var disclaimerDefendantAttorney = new NonMvbaAttorney
				                                  {
					                                  Name = "DA",
					                                  BarNumber = "B2365",
					                                  FirmName = "Freebirds2"
				                                  };
				var disclaimerAnswer = new Answer
				                       {
					                       Id = 2,
					                       AnswerType = AnswerType.Disclaimer,
					                       AnswerDate = new DateTime(2010, 2, 1),
					                       Attorney = disclaimerDefendantAttorney
				                       };
				disclaimerAnswer.Defendants.Add(_disclaimerDefendant);
				_disclaimerDefendant.Answers.Add(disclaimerAnswer);
				_case.Defendants.Add(_disclaimerDefendant);
				_case.Answers.Add(disclaimerAnswer);
				_templateData.DefendantAttorneys.Add(disclaimerDefendantAttorney.BarNumber);

				// ---------- 3

				_personalLiabilityGeneralDenialDefendant = new Defendant
				                                           {
					                                           Id = 3,
					                                           Name = "Defendant3",
					                                           Capacity = Capacity.PersonalLiability
				                                           };
				var personalLiabilityGeneralDenialDefendantAttorney = new NonMvbaAttorney
				                                                      {
					                                                      Name = "PL GDA",
					                                                      BarNumber = "C2375",
					                                                      FirmName = "Freebirds3"
				                                                      };
				var personalLiabilityGeneralDenialAnswer = new Answer
				                                           {
					                                           Id = 3,
					                                           AnswerType = AnswerType.GeneralDenial,
					                                           AnswerDate = new DateTime(2010, 2, 1),
					                                           Attorney = personalLiabilityGeneralDenialDefendantAttorney
				                                           };
				personalLiabilityGeneralDenialAnswer.Defendants.Add(_personalLiabilityGeneralDenialDefendant);
				_personalLiabilityGeneralDenialDefendant.Answers.Add(personalLiabilityGeneralDenialAnswer);
				_case.Defendants.Add(_personalLiabilityGeneralDenialDefendant);
				_case.Answers.Add(personalLiabilityGeneralDenialAnswer);
				_templateData.DefendantAttorneys.Add(personalLiabilityGeneralDenialDefendantAttorney.BarNumber);

				// ------- 4

				_noPersonalLiabilityGeneralDenialDefendant = new Defendant
				                                             {
					                                             Id = 4,
					                                             Name = "Defendant4",
					                                             Capacity = Capacity.NoPersonalLiability
				                                             };
				var noPersonalLiabilityGeneralDenialDefendantAttorney = new NonMvbaAttorney
				                                                        {
					                                                        Name = "NPL GDA",
					                                                        BarNumber = "D1111",
					                                                        FirmName = "Freebirds4"
				                                                        };
				var noPersonalLiabilityGeneralDenialAnswer = new Answer
				                                             {
					                                             Id = 4,
					                                             AnswerType = AnswerType.GeneralDenial,
					                                             AnswerDate = new DateTime(2013, 4, 8),
					                                             Attorney = noPersonalLiabilityGeneralDenialDefendantAttorney
				                                             };
				noPersonalLiabilityGeneralDenialAnswer.Defendants.Add(_noPersonalLiabilityGeneralDenialDefendant);
				_noPersonalLiabilityGeneralDenialDefendant.Answers.Add(noPersonalLiabilityGeneralDenialAnswer);
				_case.Defendants.Add(_noPersonalLiabilityGeneralDenialDefendant);
				_case.Answers.Add(noPersonalLiabilityGeneralDenialAnswer);

				_templateData.DefendantAttorneys.Add(noPersonalLiabilityGeneralDenialDefendantAttorney.BarNumber);
			}

			private void Return_attorneys_in_the_right_order()
			{
				_attorneys.Count.ShouldBeEqualTo(5);
				var nonMvbaAttorney = new NonMvbaAttorney();
				var signingAttorneyDescription = nonMvbaAttorney.AttorneysForText + " " + RepresentationType.Plaintiff.SingularDescription;
				_attorneys.First().PartiesRepresented.GetPartyTypesRepresented(nonMvbaAttorney).ShouldContain(signingAttorneyDescription);

				var adLitemAttorneyDescription = "ATTORNEY " + RepresentationType.AdLitem.SingularDescription;
				_attorneys.Skip(1).First().PartiesRepresented.GetPartyTypesRepresented(nonMvbaAttorney).ShouldContain(adLitemAttorneyDescription);

				var nonMvbaClientAttorneyDescription = nonMvbaAttorney.AttorneysForText + " " + RepresentationType.ActualIntervenor.SingularDescription;
				_attorneys.Skip(2).First().PartiesRepresented.GetPartyTypesRepresented(nonMvbaAttorney).ShouldContain(nonMvbaClientAttorneyDescription);

				var defendantAttorneyDescription = nonMvbaAttorney.AttorneysForText + " " + RepresentationType.Defendant.SingularDescription;
				_attorneys.Skip(3).First().PartiesRepresented.GetPartyTypesRepresented(nonMvbaAttorney).ShouldContain(defendantAttorneyDescription);
				_attorneys.Skip(4).First().PartiesRepresented.GetPartyTypesRepresented(nonMvbaAttorney).ShouldContain(defendantAttorneyDescription);

			}

			private void Signing_attorney()
			{
				_templateData.SigningAttorney = new Attorney
				                                {
					                                Id = 1,
					                                Name = "SA",
					                                BarNumber = "D2345",
                                                    Office = new Office{MailingAddress = new Address{Street = "700 Jeffrey Way", City = "Round Rock", State = State.Texas, ZipCode = "78664"}}
				                                };

				_plaintiff = new Party
				             {
					             Id = 2,
					             Name = "Sam John",
					             ClientType = ClientType.MvbaClient,
					             PartyType = SuitCaseEntityType.Plaintiff
				             };
				_case.Parties.Add(_plaintiff);
			}
		}
	}
}