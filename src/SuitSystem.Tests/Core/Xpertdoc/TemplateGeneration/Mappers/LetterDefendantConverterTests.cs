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
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Case = SuitSystem.Core.Domain.Case;
using CaseFee = SuitSystem.Core.Domain.CaseFee;
using Defendant = SuitSystem.Core.Domain.Defendant;
using Party = SuitSystem.Core.Domain.Party;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class LetterDefendantConverterTests
	{
		[TestFixture]
		public class When_asked_to_get_a_letter_defendant : IntegrationTestBase
		{
			private const string ControlNumber = "C1234";
			private const int TaxYearToBeExcluded = 2008;
			private CaseDetailsModelForTemplates _caseDetails;
			private ContactDetails _contactDetails;
			private DocumentType _documentType;
			private LetterDefendantModelForTemplates _expectedResult;
			private Jurisdiction _jurisdiction;
			private List<JurisdictionTaxSummaryModelForTemplates> _jurisdictionTaxSummaries;
			private ConvertToLetterDefendantModelForTemplates _letterDefendantConverter;
			private MvbaContactModelForTemplates _mvbaContact;
			private LetterDefendantModelForTemplates _result;
			private Defendant _source;
			private TitleResearchFeeSummaryModelForTemplates _titleResearchFeeSummary;
			private TitleStylingTemplateData _titleStylingTemplateData;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_letterDefendantConverter = IoCUtility.GetInstance<ConvertToLetterDefendantModelForTemplates>();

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
				_titleStylingTemplateData = new TitleStylingTemplateData
				{
					CauseNumber = "C1234",
					CountyName = "Anderson",
					CourtNumber = "12",
					DefendantStyling = "DS",
					IsInCountyCourtAtLaw = false,
					IsInDistrictCourt = true,
					IsTaxWarrant = false,
					PlaintiffNames = new List<string>(),
					PlaintiffStyling = "PS"
				};
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_judgment_lienholder_capacity()
			{
				Test.Given(_letterDefendantConverter)
					.When(Asked_to_convert_to_letter_defendant)
					.With(Valid_defendant_with_judgment_lienholder_capacity)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_lienholder_capacity()
			{
				Test.Given(_letterDefendantConverter)
					.When(Asked_to_convert_to_letter_defendant)
					.With(Valid_defendant_with_lienholder_capacity)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_no_personal_liability_capacity()
			{
				Test.Given(_letterDefendantConverter)
					.When(Asked_to_convert_to_letter_defendant)
					.With(Valid_defendant_with_no_personal_liability_capacity)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_no_tracts__should_use_the_address_and_contact_info_of_the_lead_plaintiff()
			{
				Test.Given(_letterDefendantConverter)
					.When(Asked_to_convert_to_letter_defendant)
					.With(Valid_defendant_with_judgment_lienholder_capacity)
					.With(No_tracts)
					.With(A_Plaintiff)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_personal_liability_capacity()
			{
				Test.Given(_letterDefendantConverter)
					.When(Asked_to_convert_to_letter_defendant)
					.With(Valid_defendant_with_personal_liability_capacity)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_government_defendant_with_judgment_lienholder_capacity()
			{
				Test.Given(_letterDefendantConverter)
					.When(Asked_to_convert_to_letter_defendant)
					.With(Valid_government_defendant_with_judgment_lienholder_capacity)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_government_defendant_with_lienholder_capacity()
			{
				Test.Given(_letterDefendantConverter)
					.When(Asked_to_convert_to_letter_defendant)
					.With(Valid_government_defendant_with_lienholder_capacity)
					.Should(Map_the_values)
					.Verify();
			}

			private void A_Plaintiff()
			{
				var plaintiff = new Party
				                {
					                Name = "foo",
					                PartyType = SuitCaseEntityType.Plaintiff,
					                ClientSubjurisdiction = new Subjurisdiction
					                                        {
						                                        Jurisdiction = _jurisdiction
					                                        }
				                };
				_source.Case.Parties.Add(plaintiff);
// ReSharper disable once PossibleNullReferenceException
				_jurisdiction.LetterheadOffice = new Office
				                                 {
					                                 MailingAddress = _source.Case.FilingCounty.Clerks.First(x => x.ClerkType == ClerkType.DistrictClerk).Address
				                                 };

				_expectedResult.Plaintiffs.Add(plaintiff.Name);
				_expectedResult.LetterHeadOfficeAddress = _jurisdiction.LetterheadOffice.MailingAddress.ToLetterAddress();
				_titleStylingTemplateData.PlaintiffNames.Add(plaintiff.Name);
			}

			private void Asked_to_convert_to_letter_defendant()
			{
				_result = _letterDefendantConverter.Convert(_source, SettingLocationType.IndividualCourt, null, CourtType.District, null, TaxYearToBeExcluded, 2, _documentType);
			}

			private void Map_the_values()
			{
				var stateTester = new MappingTester<ContactDetailsState>();
				var mapResult = stateTester.Verify(_result.Address.State, _expectedResult.Address.State);
				mapResult.IsValid.ShouldBeTrue("State: "+mapResult);

				_result.Address.State = _expectedResult.Address.State;  // work around failure due to diff object reference

				var addressTester = new MappingTester<ContactDetails>();
				mapResult = addressTester.Verify(_result.Address, _expectedResult.Address);
				mapResult.IsValid.ShouldBeTrue("Address: "+mapResult);

				_result.Address = _expectedResult.Address; // work around failure due to diff object reference

				var mapperTester = new MappingTester<LetterDefendantModelForTemplates>();
				mapResult = mapperTester.Verify(_result, _expectedResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}

			private void No_tracts()
			{
				_source.UnlinkAllTracts();
				_expectedResult.HasLienHolders = false;
				_expectedResult.LienHolders = "";
			}

			private void Valid_defendant()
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
						                              Street = "800 Margot Way",
						                              City = "Round Rock",
						                              State = State.Texas,
						                              ZipCode = "78664"
					                              }
				                    };
				filingCounty.Clerks.Add(districtClerk);
				var @case = new Case
				{
					Id = 1,
					ControlNumber = ControlNumber,
					CauseNumber = "C1234",
					FilingCounty = filingCounty,
					FilingCourt = new StateCourt
					{
						CourtNumber = "12",
						CourtType = CourtType.District,
					},
					PlaintiffStyling = "PS",
					DefendantStyling = "DS"
				};
				_source = new Defendant
				          {
					          Id = 1,
					          Name = "D1",
					          BusinessStatus = BusinessStatus.Active,
							  MailingAddress = new AddressWithCountry
					                           {
						                           Street = "700 Jeffrey Way",
						                           City = "Round Rock",
						                           State = State.Texas,
						                           ZipCode = "78664",
												   CountryType = Country.UnitedStates
                              },
                              DefendantType = SuitDefendantType.Individual
                };
				@case.Defendants.Add(_source);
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
						                                  Street = "One Dell Way",
						                                  City = "Round Rock",
						                                  State = State.Texas,
						                                  CountryType = Country.UnitedStates
					                                  }
				                 };
				_source.Case.Defendants.Add(defendant2);
				tract.Defendants.Add(defendant2);

				var defendant3 = new Defendant
				                 {
					                 Id = 3,
					                 Name = "D3",
					                 Capacity = Capacity.Lienholder,
					                 DefendantType = SuitDefendantType.FederalGovernment
				                 };

				_source.Case.Defendants.Add(defendant3);
				tract.Defendants.Add(defendant3);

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
							                                                    Street = "700 Jeffrey Way",
							                                                    City = "Austin"
						                                                    }
					                                   }
				                };
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				                                {
					                                Id = 99,
					                                AccountNumber = "B99",
													Jurisdiction = new Jurisdiction
													{
														Id = 5,
														ContractLongName = "J99",
														MvbaContactPerson = "99MvbaContact",
														SuitContactOffice = new Office
														{
															Name = "99SCO"
														},
														SuitAlternatePhone = new Phone
														{
															Number = "9921234567"
														},
														LetterheadOffice = new Office
														{
															Name = "99Letter",
															MailingAddress = new Address
															{
																Street = "990 Jeffrey Way",
																City = "Austin",
																State = State.Texas
															}
														}
													},
													Inactive = true
				                                });
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				                                {
					                                Id = 1,
					                                AccountNumber = "A2",
					                                Jurisdiction = _jurisdiction,
													Inactive = false
				                                });
				_source.LinkTract(tract);
				_contactDetails = new ContactDetails
				{
					Street = "700 Jeffrey Way",
					City = "Round Rock",
					State = new ContactDetailsState
					{
						Name = State.Texas.Description,
						StateCode = State.Texas.StateCode
					},
					ZipCode = "78664",
					CountryName = Country.UnitedStates.Description,
					PhoneNumber = "",
					FaxNumber = ""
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
				_expectedResult = new LetterDefendantModelForTemplates
				                  {
					                  Name = _source.Name,
					                  Address = _contactDetails,
					                  Tracts = new List<TractModelForTemplates>(),
					                  HasLienHolders = true,
					                  MvbaContact = _mvbaContact,
					                  LienHolders = "D2",
					                  Jurisdictions = _jurisdictionTaxSummaries,
					                  TitleResearchFeeSummary = _titleResearchFeeSummary,
					                  NeedSeparatePage = _source.GetLinkedTracts().Count() > 2,
					                  PrintPersonalLiabilityLetter = false,
					                  PrintNoPersonalLiabilityLetter = false,
					                  PrintLienHolderLetter = false,
					                  PrintGovernmentLienHolderLetter = false,
					                  ControlNumber = ControlNumber,
					                  LetterHeadOfficeAddress = _jurisdiction.LetterheadOffice.MailingAddress.ToLetterAddress(),
					                  CaseDetails = _caseDetails,
					                  DistrictClerkPhoneNumber = districtClerk.Phone.ToString(),
					                  DistrictClerkMailingAddress = districtClerk.Address.FormatUsingSeparator(", "),
					                  CourtCosts = courtCostsCaseFee.Amount,
					                  Plaintiffs = _source.Case.Plaintiffs.Select(x => x.Name).ToList(),
					                  TitleStyling = _titleStylingTemplateData,
				                  };
				_expectedResult.HasWaiverOfServicePartyTypeDescription = !_expectedResult.WaiverOfServicePartyTypeDescription.IsNullOrEmpty();
			}

			private void Valid_defendant_with_judgment_lienholder_capacity()
			{
				Valid_defendant();
				_source.Capacity = Capacity.JudgmentLienholder;
				_source.DefendantType = SuitDefendantType.Bank;
				_expectedResult.PrintLienHolderLetter = true;
				_expectedResult.LienHolders = "D2 and D1";
				_expectedResult.Description = _source.GetDescription().ToString();
			}

			private void Valid_defendant_with_lienholder_capacity()
			{
				Valid_defendant();
				_source.Capacity = Capacity.Lienholder;
				_source.DefendantType = SuitDefendantType.Bank;
				_expectedResult.PrintLienHolderLetter = true;
				_expectedResult.LienHolders = "D2 and D1";
				_expectedResult.Description = _source.GetDescription().ToString();
			}

			private void Valid_defendant_with_no_personal_liability_capacity()
			{
				Valid_defendant();
				_source.Capacity = Capacity.NoPersonalLiability;
				_expectedResult.PrintNoPersonalLiabilityLetter = true;
				_expectedResult.Description = _source.GetDescription().ToString();
			}

			private void Valid_defendant_with_personal_liability_capacity()
			{
				Valid_defendant();
				_source.Capacity = Capacity.PersonalLiability;
				_expectedResult.PrintPersonalLiabilityLetter = true;
				_expectedResult.Description = _source.GetDescription().ToString();
			}

			private void Valid_government_defendant_with_judgment_lienholder_capacity()
			{
				Valid_defendant();
				_source.Capacity = Capacity.JudgmentLienholder;
				_source.DefendantType = SuitDefendantType.FederalGovernment;
				_expectedResult.PrintGovernmentLienHolderLetter = true;
				_expectedResult.Description = _source.GetDescription().ToString();
			}

			private void Valid_government_defendant_with_lienholder_capacity()
			{
				Valid_defendant();
				_source.Capacity = Capacity.Lienholder;
				_source.DefendantType = SuitDefendantType.FederalGovernment;
				_expectedResult.PrintGovernmentLienHolderLetter = true;
				_expectedResult.Description = _source.GetDescription().ToString();
			}
		}
	}
}