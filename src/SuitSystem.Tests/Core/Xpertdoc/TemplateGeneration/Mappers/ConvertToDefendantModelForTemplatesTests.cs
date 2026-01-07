using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Case = SuitSystem.Core.Domain.Case;
using Defendant = SuitSystem.Core.Domain.Defendant;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class ConvertToDefendantModelForTemplatesTests
	{
        [TestFixture]
		public class When_asked_to_set_HasAttorney
		{
			[Test][Retry(2)]
			public void Given_the_answer_attorney_has_a_name_and_the_answer_is_not_Prose__Should_set_value_to__true()
			{
				var answer = new Answer { AnswerType = AnswerType.AdLitem, Attorney = new NonMvbaAttorney { Name = "Bob" } };
				var defendant = new DefendantModelForTemplates
				{
					Attorney = new AttorneyModelForTemplates { Name = answer.Attorney.Name}
				};
				ConvertToDefendantModelForTemplates.SetHasAttorney(defendant, answer.AnswerType);
				defendant.HasAttorney.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_answer_attorney_has_a_null_name__Should_set_value_to__false()
			{
				var answer = new Answer { AnswerType = AnswerType.AdLitem, Attorney = new NonMvbaAttorney { Name = null } };
				var defendant = new DefendantModelForTemplates
				{
					Attorney = new AttorneyModelForTemplates { Name = answer.Attorney.Name }
				};
				ConvertToDefendantModelForTemplates.SetHasAttorney(defendant, answer.AnswerType);
				defendant.HasAttorney.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_answer_attorney_has_a_whitespace_name__Should_set_value_to__false()
			{
				var answer = new Answer { AnswerType = AnswerType.AdLitem, Attorney = new NonMvbaAttorney { Name = "\r\n\t" } };
				var defendant = new DefendantModelForTemplates
				{
					Attorney = new AttorneyModelForTemplates { Name = answer.Attorney.Name }
				};
				ConvertToDefendantModelForTemplates.SetHasAttorney(defendant, answer.AnswerType);
				defendant.HasAttorney.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_answer_attorney_has_an_empty_name__Should_set_value_to__false()
			{
				var answer = new Answer { AnswerType = AnswerType.AdLitem, Attorney = new NonMvbaAttorney { Name = "" } };
				var defendant = new DefendantModelForTemplates
				{
					Attorney = new AttorneyModelForTemplates { Name = answer.Attorney.Name }
				};
				ConvertToDefendantModelForTemplates.SetHasAttorney(defendant, answer.AnswerType);
				defendant.HasAttorney.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_answer_has_a_null_attorney__Should_set_value_to__false()
			{
				var answer = new Answer { AnswerType = AnswerType.AdLitem, Attorney = null };
				var defendant = new DefendantModelForTemplates
				{
					Attorney = null
				};
				ConvertToDefendantModelForTemplates.SetHasAttorney(defendant, answer.AnswerType);
				defendant.HasAttorney.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_answer_type_is_marked_Prose__Should_set_value_to__false()
			{
				var answer = new Answer { AnswerType = AnswerType.Prose, Attorney = new NonMvbaAttorney { Name = "Bob" } };
				var defendant = new DefendantModelForTemplates
				{
					Attorney = new AttorneyModelForTemplates { Name = answer.Attorney.Name }
				};
				ConvertToDefendantModelForTemplates.SetHasAttorney(defendant, answer.AnswerType);
				defendant.HasAttorney.ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_convert_a_Business_Defendant : IntegrationTestBase
		{
			private const int TaxYearToBeExcluded = 2008;

			private Case _case;
			private ContactDetails _contactDetails;
			private ConvertToDefendantModelForTemplates _converter;
			private Defendant _defendant;
			private TaxRecordSource _taxRecordSource;
			private readonly IReadOnlyList<Tract> _selectedTracts = new List<Tract>();
			private DocumentType _documentType;
			private SelectedData _selectedData;
			private TemplateData _templateData;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				var serviceHistory = new List<Citation>
				{
					new Citation
					{
						CitationDate = Convert.ToDateTime("1/2/2010"),
						ServiceAddress = new Address().FormatUsingCommaSeparator()
					}
				};

				_defendant = new Defendant
				{
					Id = 42,
					Name = "Bob",
					DefendantType = SuitDefendantType.Individual,
					Capacity = Capacity.JudgmentLienholder,
					ServicePartyType = ServicePartyType.Manager,
					ServiceAddress = new AddressWithCountryAndCounty(),
				};
				serviceHistory.ForEach(_defendant.CitationHistory.Add);

				_contactDetails = new ContactDetails
				{
					City = "Austin",
					County = "Williamson County",
					State = new ContactDetailsState
					{
						StateCode = "TX",
						Name = "Texas"
					},
					ZipCode = "78655",
					ZipPlus = "1234"
				};
				_case = new Case
				{
					Id = 1
				};
				_case.Defendants.Add(_defendant);

				_converter = IoCUtility.GetInstance<ConvertToDefendantModelForTemplates>();

				_taxRecordSource = TaxRecordSource.TractTaxRecordsSourceOnly;
				_documentType = DocumentType.GetAll().First(x => x.ShowPartiesInSignatureBlock);
				_templateData = new TemplateData();
				_selectedData = new SelectedData
				{
					CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>())
				};
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_Alias_populated()
			{
				const string john = "John";
				_defendant.Alias = john;
				var result = _converter.Convert(_defendant, _case, TaxYearToBeExcluded, _taxRecordSource, _documentType, new List<Tract>(), _selectedData);
				result.Alias.ShouldBeEqualTo(john);
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_AssociatedTractNumbers_populated()
			{
				var tracts = new List<Tract>
				{
					new Tract
					{
						AccountNumber = "001234",
						DisplayOrderNumber = 1
					},
					new Tract
					{
						AccountNumber = "001235",
						DisplayOrderNumber = 2
					},
					new Tract
					{
						AccountNumber = "001236",
						DisplayOrderNumber = 3
					}
				};
				tracts.ForEach(_case.Tracts.Add);
				var associatedTracts = tracts.Where(x => x.DisplayOrderNumber > 1).ToList();
				associatedTracts.ForEach(_defendant.LinkTract);

				var result = GetResult();
				result.AssociatedTractNumbers.ShouldBeEqualTo(associatedTracts.Select(x => x.DisplayOrderNumber).ToArray().GroupNumbersAsText());
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_Attorney_populated()
			{
				var defendantAttorney = new NonMvbaAttorney
				{
					Name = "Jinny",
					BarNumber = "8675309"
				};
				_templateData.DefendantAttorneys.Add(defendantAttorney.BarNumber);
				_defendant.Answers.Add(new Answer{Id = 121, Attorney = defendantAttorney});
				var result = GetResult();
				result.Attorney.Name.ShouldBeEqualTo(defendantAttorney.Name);
				result.Attorney.BarNumber.ShouldBeEqualTo(defendantAttorney.BarNumber);
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_Description_populated()
			{
				var result = GetResult();
				result.DescriptionWithCapacity.ShouldBeEqualTo(_defendant.GetDescriptionWithCapacity().ToString());
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_ExecutingOfficerName_populated()
			{
				var result = GetResult();
// ReSharper disable once PossibleNullReferenceException
				result.ExecutingOfficerName.ShouldBeEqualTo(ServiceOfficer.GetDefault().Description);
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_ExecutionCountyName_populated()
			{
				var result = GetResult();
				result.ExecutionCountyName.ShouldBeEqualTo(_defendant.GetExecutionCounty(_case));
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasAnswer_set_to_false_if_AnswerType_HasAnswer_is_false()
			{
				_defendant.Answers.Add(new Answer
				{
					AnswerType = AnswerType.GetAll().First(x => !x.HasAnswer)
				});
				var result = GetResult();
				result.HasAnswer.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasAnswer_set_to_false_if_Attorney_is_null()
			{
				_defendant.Answers.Add(new Answer
				{
					Attorney = null
				});
				var result = GetResult();
				result.HasAttorney.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasAnswer_set_to_true_if_AnswerType_HasAnswer_is_true()
			{
				_defendant.Answers.Add(new Answer
				{
					AnswerType = AnswerType.GetAll().First(x => x.HasAnswer)
				});
				var result = GetResult();
				result.HasAnswer.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasLienReference_set_to_false_if_LienReference_is_empty()
			{
				_defendant.LienReference = "";
				var result = GetResult();
				result.HasLienReference.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasLienReference_set_to_false_if_LienReference_is_null()
			{
				_defendant.LienReference = null;
				var result = GetResult();
				result.HasLienReference.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasLienReference_set_to_true_if_LienReference_is_not_null_and_not_empty()
			{
				_defendant.LienReference = "012abc";
				var result = GetResult();
				result.HasLienReference.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasPersonalLiability_set_to_false_if_Capacity_is_not_PersonalLiability()
			{
				_defendant.Capacity = Capacity.Lienholder;
				var result = GetResult();
				result.HasPersonalLiability.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasPersonalLiability_set_to_true_if_Capacity_is_PersonalLiability()
			{
				_defendant.Capacity = Capacity.PersonalLiability;
				var result = GetResult();
				result.HasPersonalLiability.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasPhone_set_to_false_given_empty_phone()
			{
				_defendant.Phone = new Phone();
				var result = GetResult();
				result.HasPhoneNumber.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasPhone_set_to_false_given_null_phone()
			{
				_defendant.Phone = null;
				var result = GetResult();
				result.HasPhoneNumber.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasPhone_set_to_true_given_non_empty_phone()
			{
				_defendant.Phone = new Phone
				{
					Number = "(512) 345-6789"
				};
				var result = GetResult();
				result.HasPhoneNumber.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasServiceAddress_set_to_false_given_an_empty_address()
			{
				_defendant.CitationHistory.Add(new Citation
				{
					CitationDate = new DateTime(2010, 6, 12),
					ServiceAddress = new Address().FormatUsingCommaSeparator()
				});
				var result = GetResult();
				result.HasServiceAddress.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasServiceAddress_set_to_true_given_non_empty_address()
			{
				_defendant.ServiceAddress = new AddressWithCountryAndCounty
				{
					Street = "123 Main st."
				};
				_defendant.CitationHistory.Add(new Citation
				{
					CitationDate = Convert.ToDateTime("4/2/2010")
				});
				var result = GetResult();
				result.HasServiceAddress.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasServiceParty_set_to_false_if_ServiceParty_is_null()
			{
				_defendant.ServiceParty = null;
				var result = GetResult();
				result.HasServiceParty.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_HasServiceParty_set_to_true_if_ServiceParty_is_not_null_and_not_empty()
			{
				_defendant.ServiceParty = "Citation Party";
				_defendant.CitationHistory.Add(new Citation
				{
					CitationDate = Convert.ToDateTime("4/2/2010")
				});
				var result = GetResult();
				result.HasServiceParty.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_IsBeingServedByPrivateProcessServer_set_to_false_if_ServiceType_is_not_of_type_PrivateProcessServer()
			{
				_defendant.ServiceType = ServiceType.CertifiedMail;

				var result = GetResult();
				result.IsBeingServedByPrivateProcessServer.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_IsBeingServedByPrivateProcessServer_set_to_true_if_ServiceType_is_of_type_PrivateProcessServer()
			{
				_defendant.ServiceType = ServiceType.PrivateProcessServer;
				_defendant.ServiceAddress = new AddressWithCountryAndCounty
				{
					County = "Travis"
				};

				var result = GetResult();
				result.IsBeingServedByPrivateProcessServer.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_IsBeingServedByRule106_set_to_false_if_ServiceType_is_not_of_type_Rule106()
			{
				_defendant.ServiceType = ServiceType.PersonalService;
				_defendant.ServiceAddress = new AddressWithCountryAndCounty
				{
					County = "Travis"
				};
				var result = GetResult();
				result.IsBeingServedByRule106.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_IsBeingServedByRule106_set_to_true_if_ServiceType_is_of_type_Rule106()
			{
				_defendant.ServiceType = ServiceType.Rule106;
				_defendant.ServiceAddress = new AddressWithCountryAndCounty
				{
					County = "Travis"
				};
				_defendant.CitationHistory.Add(new Citation
				{
					CitationDate = Convert.ToDateTime("4/2/2010")
				});
				var result = GetResult();
				result.IsBeingServedByRule106.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_IsInactiveTexasCorporation_set_to_false_given_active_tx_corporation()
			{
				_defendant.DefendantType = SuitDefendantType.Corporation;
				_defendant.BusinessState = State.Texas;
				_defendant.BusinessStatus = BusinessStatus.Active;

				var result = GetResult();
				result.IsInactiveTexasCorporation.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_IsInactiveTexasCorporation_set_to_false_given_inactive_tx_generic_business()
			{
				_defendant.DefendantType = SuitDefendantType.GenericBusiness;
				_defendant.BusinessState = State.Texas;
				_defendant.BusinessStatus = BusinessStatus.InActive;

				var result = GetResult();
				result.IsInactiveTexasCorporation.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_IsInactiveTexasCorporation_set_to_true_given_inactive_tx_corporation()
			{
				_defendant.DefendantType = SuitDefendantType.Corporation;
				_defendant.BusinessState = State.Texas;
				_defendant.BusinessStatus = BusinessStatus.InActive;

				var result = GetResult();
				result.IsInactiveTexasCorporation.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_LienReference_populated()
			{
				const string lienReference = "Lien Reference";
				_defendant.LienReference = lienReference;
				var result = GetResult();
				result.LienReference.ShouldBeEqualTo(lienReference);
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_MailingAddress_populated()
			{
				_defendant.MailingAddress = _contactDetails.MapTo<AddressWithCountry>();
				// ReSharper disable once PossibleNullReferenceException
				_defendant.MailingAddress.State = State.Texas;
				_defendant.CitationHistory.Add(new Citation
				{
					CitationDate = Convert.ToDateTime("4/2/2010"),
					ServiceType = ServiceType.PersonalService
				});

				var result = GetResult();
				_contactDetails.County = null;
				result.MailingAddressAsString.ShouldBeEqualTo(_contactDetails.FormatUsingNewlineSeparator());
				result.MailingAddressAsString.ShouldNotContain("County");
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_MailingAddress_set_to_unknown_if_service_type_is_citation_by_posting()
			{
				_defendant.MailingAddress = new AddressWithCountry
				{
					City = "Austin"
				};
				_defendant.CitationHistory.Add(new Citation
				{
					CitationDate = Convert.ToDateTime("4/2/2010"),
					ServiceType = ServiceType.CitationByPosting
				});

				var result = GetResult();
				result.MailingAddressAsString.ShouldBeEqualTo("Address Unknown");
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_MailingAddress_set_to_unknown_if_service_type_is_citation_by_publication()
			{
				_defendant.MailingAddress = new AddressWithCountry
				{
					City = "Austin"
				};
				_defendant.CitationHistory.Add(new Citation
				{
					CitationDate = Convert.ToDateTime("4/2/2010"),
					ServiceType = ServiceType.CitationByPublication
				});

				var result = GetResult();
				result.MailingAddressAsString.ShouldBeEqualTo("Address Unknown");
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_Name_populated()
			{
				var result = GetResult();
				result.Name.ShouldBeEqualTo(_defendant.Name);
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_NameWithAlias_populated()
			{
				var result = GetResult();
				result.NameWithAlias.ShouldBeEqualTo(_defendant.GetNameWithAlias());
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_NeedsAffidavit_populated()
			{
				var result = GetResult();
				result.NeedsAffidavit.ShouldBeEqualTo(_defendant.NeedsAffidavit());
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_NeedSelectExecutingOfficer_set_to_false_if_there_are_no_multiple_executing_officers()
			{
				_defendant.ServiceType = ServiceType.PrivateProcessServer;
				var result = GetResult();
				result.NeedSelectExecutingOfficer.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_NeedSelectExecutingOfficer_set_to_true_if_there_are_multiple_executing_officers()
			{
				_defendant.ServiceType = ServiceType.CertifiedMail;
				var result = GetResult();
				result.NeedSelectExecutingOfficer.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_Phone_populated()
			{
				_defendant.Phone = new Phone
				{
					Number = "(512) 345-6789"
				};
				var result = GetResult();
				result.PhoneNumber.ShouldBeEqualTo(_defendant.Phone.ToString());
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_SecretaryOfState_populated()
			{
				var result = GetResult();
				result.SecretaryOfState.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_Service_Address_populated()
			{
				_contactDetails.Street = "123 Main St.";
				_contactDetails.County = "Travis";
				_defendant.ServiceAddress = _contactDetails.MapTo<AddressWithCountryAndCounty>();
				// ReSharper disable once PossibleNullReferenceException
				_defendant.ServiceAddress.State = State.Texas;
				var result = GetResult();
				result.ServiceAddress.FormatUsingSeparator(", ").ShouldBeEqualTo(_contactDetails.FormatUsingSeparator(", "));
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_Service_AddressState_populated()
			{
				var state = State.Arizona;
				_defendant.ServiceAddress = new AddressWithCountryAndCounty
				{
					State = state
				};
				_defendant.CitationHistory.Add(new Citation
				{
					CitationDate = Convert.ToDateTime("4/2/2010")
				});
				var result = GetResult();
				result.ServiceAddressState.ShouldBeEqualTo(state.Description);
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_ServiceParty_populated()
			{
				const string serviceParty = "Citation Party";
				_defendant.ServiceParty = serviceParty;
				_defendant.CitationHistory.Add(new Citation
				{
					CitationDate = Convert.ToDateTime("4/2/2010")
				});
				var result = GetResult();
				result.ServiceParty.ShouldBeEqualTo(serviceParty);
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_ServicePartyWithPartyType_populated()
			{
				var result = GetResult();
				result.ServicePartyDescription.ShouldBeEqualTo(_defendant.GetServicePartyDescription());
			}

			[Test][Retry(2)]
			public void Should_return_a_Defendant_with_Tracts_populated()
			{
				var @case = new Case { Id = 2 };
				var tract = new Tract{Id = 1, AccountNumber = "ABC"};
				@case.Tracts.Add(tract);
				var tractPropertyAccount = new TractPropertyAccount{Id = 11, AccountNumber = "ABC123"};
				tractPropertyAccount.TractTaxRecords.Add(new TractTaxRecord{Id = 111, TaxYear = 2018, Subjurisdiction = new Subjurisdiction()});
				tract.TractPropertyAccounts.Add(tractPropertyAccount);
				_defendant.LinkTract(tract);
				@case.Defendants.Add(_defendant);
				var result = GetResult();
				result.Tracts.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_set_AssociatedTractLiabilityDescription_to__Interest_in__when_Defendant_has_no_personal_liability()
			{
				_defendant.Capacity = Capacity.NoPersonalLiability;
				var result = GetResult();
				result.AssociatedTractLiabilityIsInterestIn.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_set_AssociatedTractLiabilityDescription_to__Interest_in__when_Defendant_has_personal_liability()
			{
				_defendant.Capacity = Capacity.PersonalLiability;
				var result = GetResult();
				result.AssociatedTractLiabilityIsInterestIn.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_set_AssociatedTractLiabilityDescription_to__Lien_on__when_Defendant_is_judgment_lienholder()
			{
				_defendant.Capacity = Capacity.JudgmentLienholder;
				var result = GetResult();
				result.AssociatedTractLiabilityIsInterestIn.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_set_AssociatedTractLiabilityDescription_to__Lien_on__when_Defendant_is_lienholder()
			{
				_defendant.Capacity = Capacity.Lienholder;
				var result = GetResult();
				result.AssociatedTractLiabilityIsInterestIn.ShouldBeFalse();
			}

			private DefendantModelForTemplates GetResult()
			{
				_selectedData.CaseAttorneyLookup = new CaseAttorneyLookup(IoCUtility.GetInstance<IMediator>());
				_selectedData.CaseAttorneyLookup.Populate(_templateData.SigningAttorney, _templateData.SecondaryAttorney, _templateData.IncludeSignature, _templateData.DefendantAttorneys, _templateData.DocumentSelectionType, _case, _documentType);
				return _converter.Convert(_defendant, _case, TaxYearToBeExcluded, _taxRecordSource, _documentType, _selectedTracts, _selectedData);
			}
		}

	}
}