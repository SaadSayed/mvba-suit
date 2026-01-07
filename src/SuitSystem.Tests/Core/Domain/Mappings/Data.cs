using System;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Tests.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class Data
	{
		public static Address GetAddress()
		{
			return new Address
				{
					Street = "One Dell Way",
					City = "Round Rock",
					ZipCode = "78682"
				};
		}

		public static AddressWithCountryAndCounty GetAddressWithCounty1()
		{
			return new AddressWithCountryAndCounty
				{
					Street = "One Dell Way",
					City = "Round Rock",
					County = "Hays",
					ZipCode = "78682"
				};
		}

		public static Answer GetAnswer()
		{
			return new Answer
				{
					AnswerDate = GetDate(),
					AnswerType = AnswerType.AdLitem,
					Attorney = GetDefendantAttorney()
				};
		}

		public static Case GetCase()
		{
			return new Case
				{
					ControlNumber = "C123",
					CauseNumber = "C1234",
					DateCreated = GetDate(),
					DefendantStyling = "Defendant Styling",
					PlaintiffStyling = "Plaintiff Styling",
					FileDate = GetDate(),
					PetitionAmendNumber = 1,
					LatestPetitionAmendFileDate = DateTime.Today,
					FilingCourtType = CourtType.District,
					SuitType = SuitType.Suit,
					JudgmentDate = GetDate()
				};
		}

		public static BankruptcyCase GetBankruptcyCase()
		{
			return new BankruptcyCase
				{
					CaseNumber = "09-12345",
					DateFiled = DateTime.Today,
					ChapterType = ChapterType.Chapter11,
					Court = GetBankruptcyCourt(),
					SigningAttorney = GetSigningBankruptcyAttorney(),
					CreateDate = DateTime.Today,
					CreatedBy = GetUser(),
					Status = GetBankruptcyStatus(),
					StatusDate = DateTime.Today
				};
		}

		public static CaseEvent GetCaseEvent()
		{
			return new CaseEvent
				{
					Event = SuitCaseEventType.DocumentCreated,
					Document = DocumentType.Petition,
					CreateDate = GetDate(),
					CreatedBy = GetUser(),
					Details = "Details",
					ReferenceId = 2
				};
		}

		public static CaseFee GetCaseFee()
		{
			return new CaseFee
				{
					Amount = 10.98m,
					Description = "Test",
					Type = SuitCaseFeeType.Liens,
					Payee = "Payee"
				};
		}

		public static Citation GetCitation()
		{
			return new Citation
				{
					CitationDate = GetDate(),
					Comments = "Comments",
					IssueDate = GetDate(),
					Outcome = ServiceOutcomeType.Served,
					OutcomeDate = GetDate(),
					ServiceParty = "Service Party",
					ServicePartyType = ServicePartyType.Attorney,
					ServiceType = ServiceType.CertifiedMail,
					ServiceAddress = GetAddress().FormatUsingCommaSeparator(),
					SecretaryOfStateType = SecretaryOfStateType.GetAll().First()
				};
		}

		public static Clerk GetClerk()
		{
			return new Clerk
				{
					ClerkType = ClerkType.DistrictClerk,
					CourtesyTitle = CourtesyTitleType.Ms,
					Name = "Janice Staples",
					Fax = GetFax(),
					Phone = GetPhone()
				};
		}

		public static County GetCounty()
		{
			return new County
				{
					Name = "Anderson",
					CountySeat = "Palestine",
					TaxMasterName = "Tax Master Name",
					TaxMasterTitle = "Tax Master Title",
					ServiceOfficer = ServiceOfficer.Sheriff
				};
		}

		public static DateTime GetDate()
		{
			return Convert.ToDateTime("2/2/2010");
		}

		public static Defendant GetDefendant()
		{
			return new Defendant
				{
					Alias = "Alias",
					BusinessStatus = BusinessStatus.Active,
					Capacity = Capacity.Lienholder,
					DefendantType = SuitDefendantType.Bank,
					Information = "Defendant Information",
					LienReference = "Lien Reference",
					Name = "Defendant Name",
					ServiceParty = "Service Party",
					ServicePartyType = ServicePartyType.Attorney,
					ServiceType = ServiceType.CertifiedMail,
					ServiceAddress = GetAddressWithCounty1(),
					SecretaryOfStateType = SecretaryOfStateType.GetAll().First(),
					Phone = GetPhone()
				};
		}

		public static NonMvbaAttorney GetDefendantAttorney()
		{
			var attorney = new NonMvbaAttorney
				{
					Name = "Allen, Harvey",
					BarNumber = "B283446",
					FirmName = SystemDefaults.CompanyName
				};
			return attorney;
		}

		public static Phone GetFax()
		{
			return new Phone
				{
					Number = "(512) 765-4321",
					Extension = "4321"
				};
		}

		public static Jurisdiction GetJurisdiction()
		{
			return new Jurisdiction
				{
					BaseTaxType = BaseTaxType.Total,
					CollectsTitleResearchFee = false,
					ContractLongName = "County of Anderson",
					ContractSortName = "Anderson County",
					JurisdictionCode = "L001",
					PlaintiffLongName = "County of Anderson",
					DisplayOrderNumber = 2,
					TitleResearchFee = 68.0m
				};
		}

		public static LegalAssistant GetLegalAssistant()
		{
			var legalAssistant = new LegalAssistant
				{
					LoginName = "68",
					Name = "Doe, John",
					Signature = "John Doe"
				};
			return legalAssistant;
		}

		public static NonMvbaClientTract GetNonMvbaClientTract()
		{
			return new NonMvbaClientTract
				{
					TotalDue = 10.0m,
					TaxYear = "2002"
				};
		}

		public static Office GetOffice()
		{
			var office = new Office
				{
					Name = "Denton",
					MailingAddress = new Address()
				};
			return office;
		}

		public static Party GetParty()
		{
			return new Party
				{
					Name = "party",
					PartyType = SuitCaseEntityType.Plaintiff,
					ClientType = ClientType.NonMvbaClient
				};
		}

		public static Phone GetPhone()
		{
			return new Phone
				{
					Number = "(512) 123-4567",
					Extension = "1234"
				};
		}

		public static Attorney GetSecondaryAttorney()
		{
			var attorney = new Attorney
				{
					LoginName = "68",
					Name = "Doe, John",
					Signature = "John Doe",
					BarNumber = "B987456"
				};
			return attorney;
		}

		public static Attorney GetSigningAttorney()
		{
			var attorney = new Attorney
				{
					LoginName = "65",
					Name = "Allen, Harvey",
					Signature = "Harvey Allen",
					BarNumber = "B283446"
				};
			return attorney;
		}

		public static NonMvbaAttorney GetNonMvbaSigningAttorney()
		{
			var attorney = new NonMvbaAttorney
				{
					Name = "Allen, Harvey",
					BarNumber = "B283446",
					FirmName = SystemDefaults.CompanyName
				};
			return attorney;
		}

		public static Attorney GetSigningBankruptcyAttorney()
		{
			var attorney = new Attorney
				{
					LoginName = "65",
					Name = "Reed, Michael",
					Signature = "Michael Reed",
					BarNumber = "B283488"
				};
			return attorney;
		}

		public static StateCourt GetStateCourt()
		{
			return new StateCourt
				{
					CourtNumber = "304",
					CourtType = CourtType.CountyCourtAtLaw
				};
		}

		public static BankruptcyCourt GetBankruptcyCourt()
		{
			return new BankruptcyCourt
				{
					Id = 3,
					State = State.Texas,
					District = "District",
					Division = "Division"
				};
		}

		public static BankruptcyStatusType GetBankruptcyStatus()
		{
			return BankruptcyStatusType.Pending;
		}

		public static Subjurisdiction GetSubjurisdiction()
		{
			return new Subjurisdiction
				{
					ContractLongName = "County of Anderson",
					ContractShortName = "County",
					ContractSortName = "Anderson County",
					ContractStatus = ContractStatus.Active,
					Key = "65",
					IsClient = true,
					SuitName = "plaintiff",
					DisplayOrderNumber = 1,
					SubjurisdictionCode = "000"
				};
		}

		public static Tract GetTract()
		{
			return new Tract
				{
					AssessedName = "Assessed Name",
					DeedReference = "Deed Reference",
					LegalDescription = "Legal Description",
					MarketValue = 10.08m,
					DisplayOrderNumber = 14563
				};
		}

		public static TractPropertyAccount GetTractPropertyAccount()
		{
			return new TractPropertyAccount
				{
					AccountNumber = "A1234",
					GeoNumber = "G1234",
					AssessedName = "Assessed Name",
					DeedReference = "Deed Reference",
					LegalDescription = "Legal Description"
				};
		}

		public static TractTaxRecord GetTractTaxRecord()
		{
			return new TractTaxRecord
				{
					BaseTax = 1.2m,
					CancelIndicator = CancelIndicatorType.Yes,
					DelinquencyDate = GetDate(),
					InterestSinkingTax = 0.1m,
					MaintenanceOperationsTax = 04m,
					PaidIndicator = PaidIndicatorType.Half,
					TaxYear = 2009
				};
		}

		public static BankruptcyTaxRecord GetBankruptcyTaxRecord()
		{
			return new BankruptcyTaxRecord
				{
					BaseTax = 1.2m,
					CancelIndicator = CancelIndicatorType.Yes,
					DelinquencyDate = GetDate(),
					InterestSinkingTax = 0.1m,
					MaintenanceOperationsTax = 04m,
					PaidIndicator = PaidIndicatorType.Half,
					TaxYear = 2009
				};
		}

		public static BankruptcyTract GetBankruptcyTract()
		{
			return new BankruptcyTract
				{
					AssessedName = "Assessed Name",
					LegalDescription = "Legal Description",
					DisplayOrderNumber = 14563
				};
		}

		public static BankruptcyPropertyAccount GetBankruptcyPropertyAccount()
		{
			return new BankruptcyPropertyAccount
				{
					AccountNumber = "A1234",
					GeoNumber = "G1234",
					AssessedName = "Assessed Name",
					LegalDescription = "Legal Description"
				};
		}

		public static BankruptcyTaxRecord BankruptcyGetTractTaxRecord()
		{
			return new BankruptcyTaxRecord
				{
					BaseTax = 1.2m,
					CancelIndicator = CancelIndicatorType.Yes,
					DelinquencyDate = GetDate(),
					InterestSinkingTax = 0.1m,
					MaintenanceOperationsTax = 04m,
					PaidIndicator = PaidIndicatorType.Half,
					TaxYear = 2009
				};
		}

		public static User GetUser()
		{
			return new User
				{
					FirstName = "Harvey",
					LastName = "Allen",
					LoginName = "hallen",
					MiddleName = "M.",
					PreferredName = "Harvey"
				};
		}
	}
}