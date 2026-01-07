using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;
using CaseFee = SuitSystem.Core.Domain.CaseFee;
using Defendant = SuitSystem.Core.Domain.Defendant;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class LetterAttorneyConverterTests
	{
		[TestFixture]
		public class When_asked_to_get_a_letter_defendant : IntegrationTestBase
		{
			private const string ControlNumber = "C1234";
			private const int TaxYearToBeExcluded = 2008;
			private CaseDetailsModelForTemplates _caseDetails;
			private ContactDetails _contactDetails;
			private LetterAttorneyModelForTemplates _expectedResult;
			private Jurisdiction _jurisdiction;
			private List<JurisdictionTaxSummaryModelForTemplates> _jurisdictionTaxSummaries;
			private ConvertToLetterAttorneyModelForTemplates _letterAttorneyConverter;
			private MvbaContactModelForTemplates _mvbaContact;
			private LetterAttorneyModelForTemplates _result;
			private CaseAttorney _source;
			private TitleResearchFeeSummaryModelForTemplates _titleResearchFeeSummary;
			private DocumentType _documentType;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_letterAttorneyConverter = IoCUtility.GetInstance<ConvertToLetterAttorneyModelForTemplates>();

				_jurisdictionTaxSummaries = new List<JurisdictionTaxSummaryModelForTemplates>();
				_titleResearchFeeSummary = new TitleResearchFeeSummaryModelForTemplates
				{
					HasValue = false,
					MailingAddress = "P.O. Box 1269, Round Rock, TX 78680-1269",
					Name = "McCreary, Veselka, Bragg & Allen, P.C.",
					Paid = false,
					TotalAmountDue = 0
				};
				_documentType = DocumentType.SuitInquiryLetter;
			}

			[Test][Retry(2)]
			public void Given_a_CaseAttorney()
			{
				Test.Given(_letterAttorneyConverter)
					.When(Asked_to_convert_to_letter_attorney)
					.With(Valid_CaseAttorney)
					.Should(Map_the_values)
					.Verify();
			}

			private void Asked_to_convert_to_letter_attorney()
			{
				_result = _letterAttorneyConverter.Convert(_source, TaxYearToBeExcluded, 2, _documentType, SettingLocationType.IndividualCourt, "", CourtType.District, null);
			}


			private void Map_the_values()
			{
				var mapperTester = new MappingTester<LetterAttorneyModelForTemplates>();
				var mapResult = mapperTester.Verify(_result, _expectedResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}

			private void Valid_CaseAttorney()
			{
				var filingCounty = new County
					{
						Id = 1,
						Name = "Anderson"
					};
				filingCounty.Clerks.Add(new Clerk
					{
						Id = 11,
						Name = "CC",
						ClerkType = ClerkType.CountyClerk,
						Phone = new Phone
							{
								Number = "7890123"
							},
						Address = new Address
							{
								Street = "123 Street"
							}
					});
				var districtClerk = new Clerk
					{
						Id = 12,
						Name = "DC",
						ClerkType = ClerkType.DistrictClerk,
						Phone = new Phone
							{
								Number = "1234587"
							},
						Address = new Address
							{
								Street = "700 Jeffrey Way"
							}
					};
				filingCounty.Clerks.Add(districtClerk);
				_source = new CaseAttorney
					{
						Attorney = new NonMvbaAttorney
							{
								Name = "D1",
								Address = new Address
									{
										Street = "700 Jeffrey Way",
										City = "Round Rock",
										State = State.Texas,
										ZipCode = "78664"
									}
							},
						Case = new Case
							{
								Id = 1,
								ControlNumber = ControlNumber,
								CauseNumber = "C1234",
								FilingCounty = filingCounty,
								FilingCourt = new StateCourt
									{
										CourtNumber = "12"
									},
								PlaintiffStyling = "PS",
								DefendantStyling = "DS"
							}
					};
				var courtCostsCaseFee = new CaseFee
					{
						Id = 21,
						Amount = 100.0m,
						Type = SuitCaseFeeType.CourtCosts
					};
				_source.Case.CaseFees.Add(courtCostsCaseFee);
				var tract = new Tract
					{
						Id = 1,
						AccountNumber = "A1"
					};
				_source.Case.Tracts.Add(tract);

				var defendant2 = new Defendant
					{
						Id = 2,
						Name = "D2",
						Capacity = Capacity.Lienholder,
						DefendantType = SuitDefendantType.Bank,
						MailingAddress = new AddressWithCountry
						                 {
								Street = "One Dell Way"
							}
					};
				_source.Case.Defendants.Add(defendant2);
				_source.Defendants.Add(defendant2);
				defendant2.LinkTract(tract);

				var defendant3 = new Defendant
					{
						Id = 3,
						Name = "D3",
						Capacity = Capacity.Lienholder,
						DefendantType = SuitDefendantType.FederalGovernment
					};

				_source.Case.Defendants.Add(defendant3);
				defendant3.LinkTract(tract);

				_jurisdiction = new Jurisdiction
					{
						Id = 5,
						ContractLongName = "J1",
						MvbaContactPerson = "MvbaContact",
						SuitContactOffice = new Office
							{
								Name = "SCO",
                                MailingAddress = new Address
                                {
                                    City = "Round Rock"
                                }
							},
						SuitAlternatePhone = new Phone
							{
								Number = "5121234567"
							},
						LetterheadOffice = new Office
							{
								Name = "Letter",
								MailingAddress = new Address
									{
										Street = "700 Jeffrey Way"
									}
							}
					};
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
					{
						Id = 99,
						AccountNumber = "B99",
						Jurisdiction = new Jurisdiction
						{
							Id = 99,
							ContractLongName = "J99",
							MvbaContactPerson = "MvbaContact",
							SuitContactOffice = new Office
							{
								Name = "SCO99"
							},
							SuitAlternatePhone = new Phone
							{
								Number = "9921234567"
							},
							LetterheadOffice = new Office
							{
								Name = "Letter",
								MailingAddress = new Address
								{
									Street = "990 Jeffrey Way"
								}
							}
						},
						Inactive = true
					});
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
					{
						Id = 1,
						AccountNumber = "A2",
						Jurisdiction = _jurisdiction
					});
				defendant3.LinkTract(tract);
				_source.Defendants.Add(defendant3);
				_contactDetails = new ContactDetails
				{
					CareOf = null,
					City = "Round Rock",
					County = null,
					FaxNumber = "",
					PhoneNumber = "",
					State = new ContactDetailsState
					{
						Name = "Texas",
						StateCode = "TX"
					},
					Street = "700 Jeffrey Way",
					ZipCode = "78664",
					ZipPlus = null,
					CountryName = null,
					PostalCode = null,
					IsForeign = false
				};

				_mvbaContact = new MvbaContactModelForTemplates
					{
						ContactOfficeName = _jurisdiction.SuitContactOffice.MailingAddress.City,
						ContactPerson = _jurisdiction.MvbaContactPerson,
						ContactPhone = _jurisdiction.SuitAlternatePhone.ToString(),
						HasContactPerson = true,
						BranchOfficeContactPhone = ""
					};

				_caseDetails = new CaseDetailsModelForTemplates
					{
						PlaintiffStyling = _source.Case.PlaintiffStyling,
						DefendantStyling = _source.Case.DefendantStyling,
						CauseNumber = _source.Case.CauseNumber,
// ReSharper disable once PossibleNullReferenceException
						Court = _source.Case.FilingCourt.GetCourtDescription(),
// ReSharper disable once PossibleNullReferenceException
						FilingCounty = _source.Case.FilingCounty.Name,
						TrialCourt = "12 Judicial District"
					};
				_expectedResult = new LetterAttorneyModelForTemplates
					{
						Name = $"{_source.Attorney.Name}, Attorney at Law",
						Address = _contactDetails,
						DefendantsRepresented = new List<string> { defendant2.Name, defendant3.Name},
						Tracts = new List<TractModelForTemplates>(),
						MvbaContact = _mvbaContact,
						Jurisdictions = _jurisdictionTaxSummaries,
						TitleResearchFeeSummary = _titleResearchFeeSummary,
						NeedSeparatePage = _source.Defendants[0].GetLinkedTracts().Count() > 2,
						ControlNumber = ControlNumber,
						LetterHeadOfficeAddress = _jurisdiction.LetterheadOffice.MailingAddress.ToLetterAddress(),
						CaseDetails = _caseDetails,
						DistrictClerkPhoneNumber = districtClerk.Phone.ToString(),
						DistrictClerkMailingAddress = districtClerk.Address.FormatUsingSeparator(", "),
						CourtCosts = courtCostsCaseFee.Amount
					};
			}
		}
	}
}