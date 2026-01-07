using System;
using System.Linq;
using System.Threading;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;

using County = SuitSystem.Core.Domain.County;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Office = SuitSystem.Core.Domain.Office;
using State = SuitSystem.Core.Common.Constants.State;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;
using SubjurisdictionCollectionFee = SuitSystem.Core.Domain.SubjurisdictionCollectionFee;
using User = SuitSystem.Core.Domain.User;

namespace SuitSystem.Tests.Core
{
    public static class NewTestObject
    {
        private static long _uniqueEnterpriseId;

        // ReSharper disable once MemberCanBePrivate.Global
        public static int NewEnterpriseId()
        {
            var counter = Interlocked.Increment(ref _uniqueEnterpriseId);
            return (int)counter;
        }
        private static int _taxYear = 1960;

        public static Attorney Attorney()
        {
            var barNumber = Guid.NewGuid().ToString();
            var name = Guid.NewGuid().ToString();
            var signature = Guid.NewGuid().ToString();
            var attorney = new Attorney
            {
                Active = true,
                BarNumber = barNumber,
                CourtesyTitle = "Ms.",
                EFileTexasGuid = Guid.NewGuid().ToString(), // so that CanFileCase is true,
                EmailAddress = barNumber + "@mvbalaw.com",
                Gender = Gender.Female,
                Initials = "mvb",
                LoginName = name,
                Name = "Generated Attorney " + NewEnterpriseId(),
                Office = Office(),
                Signature = signature,
                SignatureFont = "z"
            };
            attorney.Key = SuitSystem.Core.Domain.User.CreateKey(attorney.LoginName);
            return attorney;
        }

        public static BankruptcyCourt BankruptcyCourt([CanBeNull] State state = null, string district = "Eastern", string division = "Beaumont", string city = "Austin")
        {
            if (state is null)
            {
                state = State.Texas;
            }
            var court = new BankruptcyCourt
            {
                District = district,
                Division = division,
                State = state,
                City = city
            };
            return court;
        }

        public static BankruptcyPropertyAccount BankruptcyPropertyAccount(params Action<BankruptcyPropertyAccount>[] initialize)
        {
            var accountNumber = Guid.NewGuid().ToString();
            var jurisdiction = Jurisdiction();

            var bankruptcyPropertyAccount = new BankruptcyPropertyAccount
            {
                AccountNumber = accountNumber,
                Jurisdiction = jurisdiction,
                EnterprisePropertyAccountId = new EnterprisePropertyAccountId(jurisdiction.JurisdictionCode, accountNumber).ToString(),
                BankruptcyTract = BankruptcyTract()
            };
            foreach (var action in initialize)
            {
                action(bankruptcyPropertyAccount);
            }
            return bankruptcyPropertyAccount;
        }

        public static Attorney BankruptcySigningAttorney()
        {
            var attorney = new Attorney
            {
                BarNumber = Guid.NewGuid().ToString(),
                CourtesyTitle = "Mr.",
                Gender = Gender.Male,
                EmailAddress = "mreed@mvbalaw.com",
                Initials = "mmr",
                LoginName = Guid.NewGuid().ToString(),
                Name = "Michale Reed",
                Office = Office(),
                Signature = "Michael Reed",
                SignatureFont = "m"
            };
            attorney.Key = SuitSystem.Core.Domain.User.CreateKey(attorney.LoginName);
            return attorney;
        }

        public static BankruptcyTaxRecord BankruptcyTaxRecord(params Action<BankruptcyTaxRecord>[] initialize)
        {
            var tractTaxRecord = new BankruptcyTaxRecord
            {
                Subjurisdiction = Subjurisdiction(),
                TaxYear = _taxYear++
            };
            foreach (var item in initialize)
            {
                item(tractTaxRecord);
            }

            return tractTaxRecord;
        }

        public static BankruptcyTract BankruptcyTract(params Action<BankruptcyTract>[] initialize)
        {
            var tract = new BankruptcyTract
            {
                AccountNumber = Guid.NewGuid().ToString(),
                BankruptcyCase = BankruptcyCase()
            };
            foreach (var item in initialize)
            {
                item(tract);
            }
            return tract;
        }

        public static BankruptcyCase BankruptcyCase(params Action<BankruptcyCase>[] initialize)
        {
            var @case = new BankruptcyCase
            {
                CaseNumber = Guid.NewGuid().ToString()
            };
            foreach (var item in initialize)
            {
                item(@case);
            }
            return @case;
        }

        public static RavenBatch Batch(string name, User user)
        {
            var batch = new RavenBatch
            {
                DateCreated = DateTime.Now,
                Name = name,
                ControlNumber = GetNewControlNumber.CreateRandomControlNumber(),
                CreatedByLoginName = user.LoginName,
                OwnerLoginName = user.LoginName
            };
            return batch;
        }

        public static RavenBatchPropertyAccount BatchEnterprisePropertyAccount()
        {
            var batchPropertyAccount = new RavenBatchPropertyAccount
            {
                EnterprisePropertyAccountId = NewEnterpriseId().ToString()
            };
            return batchPropertyAccount;
        }

        public static Case Case(params Action<Case>[] initialize)
        {
            var @case = new Case();
            foreach (var item in initialize)
            {
                item(@case);
            }
            return @case;
        }

        public static CoPlaintiffType CoPlaintiffType(string name = null)
        {
            var coPlaintiffType = new CoPlaintiffType
            {
                Name = name ?? "Generated CoPlaintiff" + NewEnterpriseId(),
                Inactive = false
            };
            return coPlaintiffType;
        }

        public static CommonCoPlaintiff CommonCoPlaintiff()
        {
            var commonCoPlaintiff = new CommonCoPlaintiff
            {
                Name = "Generated CommonCoPlaintiff" + NewEnterpriseId(),
                CoPlaintiffType = CoPlaintiffType(),
                IncludeInLetters = true,
                IncludeInJudgment = true,
                IncludeInPetition = true
            };
            return commonCoPlaintiff;
        }

        public static CommonCoPlaintiffAmountType CommonCoPlaintiffAmountType()
        {
            var commonCoPlaintiffAmountType = new CommonCoPlaintiffAmountType
            {
                Description = "Generated AmountType" + NewEnterpriseId(),
                Fee = 10.0m
            };
            return commonCoPlaintiffAmountType;
        }

        public static CommonDefendant CommonDefendant()
        {
            var commonDefendant = new CommonDefendant
            {
                Name = "Generated CommonDefendant" + NewEnterpriseId(),
                Description = Guid.NewGuid().ToString()
            };
            return commonDefendant;
        }

        public static CommonServiceParty CommonServiceParty()
        {
            var commonServiceParty = new CommonServiceParty
            {
                Description = "Generated CommonServiceParty" + NewEnterpriseId()
            };
            return commonServiceParty;
        }

        public static County County(string name = null)
        {
            var county = new County
            {
                Name = name ?? "Generated County " + NewEnterpriseId(),
                EFilingApi = EFilingApi.USLegalPro
            };
            return county;
        }

        public static Defendant Defendant()
        {
            var defendant = new Defendant
            {
                Name = "Generated Defendant" + NewEnterpriseId()
            };
            return defendant;
        }

        public static Party Intervenor()
        {
            var intervenor = new Party
            {
                Name = "Generated Intervenor" + NewEnterpriseId(),
                PartyType = SuitCaseEntityType.Intervenor
            };
            return intervenor;
        }

        public static JudgmentTaxRecord JudgmentTaxRecord(params Action<JudgmentTaxRecord>[] initialize)
        {
            var judgmentTaxRecord = new JudgmentTaxRecord
            {
                Subjurisdiction = new Subjurisdiction
                {
                    SubjurisdictionCode = "Generated Subj" + NewEnterpriseId()
                },
                TaxYear = _taxYear++
            };
            foreach (var item in initialize)
            {
                item(judgmentTaxRecord);
            }

            return judgmentTaxRecord;
        }

        public static Jurisdiction Jurisdiction(params Action<Jurisdiction>[] initialize)
        {
            var identifier = "LGenerated Juris" + NewEnterpriseId();
            var entityTypeOptions = JurisdictionEntityType.GetAll().ToList();
            var jurisdiction = new Jurisdiction
            {
                JurisdictionCode = identifier.ToUpper(),
                PlaintiffLongName = "Plaintiff",
                BaseTaxType = BaseTaxType.Total,
                PaymentAddressType = PaymentAddressType.JurisdictionAddress,
                ContractLongName = "LongName-" + identifier,
                ContractSortName = "SortName-" + identifier,
                TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero,
                EntityType = entityTypeOptions[new Random().Next(entityTypeOptions.Count)]
            };
            foreach (var action in initialize)
            {
                action(jurisdiction);
            }
            return jurisdiction;
        }

        public static LawOfficer LawOfficer(County county = null)
        {
            var lawOfficer = new LawOfficer
            {
                Name = "Generated LawOfficer" + NewEnterpriseId(),
                DeputyName = "Generated Deputy" + NewEnterpriseId(),
                LawOfficerType = LawOfficerType.Sheriff,
                County = county
            };
            return lawOfficer;
        }

        public static LegalAssistant LegalAssistant()
        {
            var user = User();

            var legalAssistant = new LegalAssistant
            {
                Active = true,
                Name = "Generated LegalAsst" + NewEnterpriseId(),
                Office = Office(),
                LoginName = user.LoginName
            };


            legalAssistant.Key = SuitSystem.Core.Domain.User.CreateKey(legalAssistant.LoginName);

            return legalAssistant;
        }

        public static LegalDocument LegalDocument(DocumentType documentType)
        {
            var legalDocument = new LegalDocument();
            legalDocument.BaseFileName = Guid.NewGuid().ToString().Split('-').Last();
            legalDocument.DocumentType = documentType;
            legalDocument.Name = documentType.Description;
            legalDocument.Inactive = false;
            legalDocument.FilingType = EFileTexasFilingType.Both;

            return legalDocument;
        }

        public static LegalAssistant LitigationLegalAssistant()
        {
            var user = User();
            user.IsLitigationLegalAssistant = true;

            var legalAssistant = new LegalAssistant
            {
                Name = "Generated LegalAsst" + NewEnterpriseId(),
                Office = Office(),
                LoginName = user.LoginName
            };


            legalAssistant.Key = SuitSystem.Core.Domain.User.CreateKey(legalAssistant.LoginName);

            return legalAssistant;
        }
        public static User LitigationLegalAssistantUser()
        {
            var user = User();
            user.IsLitigationLegalAssistant = true;

            var legalAssistant = new LegalAssistant
            {
                Name = "Generated LegalAsst" + NewEnterpriseId(),
                Office = Office(),
                LoginName = user.LoginName
            };


            legalAssistant.Key = SuitSystem.Core.Domain.User.CreateKey(legalAssistant.LoginName);

            return user;
        }

        public static User User()
        {
            var user = new User
            {
                FirstName = "Generated",
                LastName = " User" + NewEnterpriseId(),
                Office = Office(),
                LoginName = Guid.NewGuid().ToString(),
                Active = true
            };

            return user;
        }

        public static Newspaper Newspaper()
        {
            var newspaper = new Newspaper
            {
                Name = "Generated Newspaper" + NewEnterpriseId()
            };
            return newspaper;
        }

        public static Clerk Clerk()
        {
            var clerk = new Clerk
            {
                Name = "Generated Clerk" + NewEnterpriseId(),
                County = County(),
                ClerkType = ClerkType.CountyClerk
            };
            return clerk;
        }

        public static Office Office()
        {
            var office = new Office
            {
                Name = "Generated Office" + NewEnterpriseId(),
                OfficeType = OfficeType.Field,
                MailingAddress = new Address
                {
                    Street = "700 Jeffrey Way",
                    City = "Round Rock",
                    State = State.Texas,
                    ZipCode = "78665"
                }
            };
            return office;
        }

        public static Participant Participant()
        {
            var participant = new Participant
            {
                Name = "Generated Participant" + NewEnterpriseId()
            };
            return participant;
        }

        public static Party Plaintiff()
        {
            var plaintiff = new Party
            {
                Name = "Generated Plaintiff" + NewEnterpriseId(),
                PartyType = SuitCaseEntityType.Plaintiff
            };
            return plaintiff;
        }

		public static StateCourt StateCourt(string courtNumber=null, [CanBeNull] CourtType courtType = null)
		{
            if (courtType is null)
            {
                courtType = CourtType.District;
            }
			var court = new StateCourt
			            {
							CourtNumber = courtNumber ?? "Generated StateCourt" + NewEnterpriseId(),
				            CourtType = courtType
            };
			return court;
		}

        public static Subjurisdiction Subjurisdiction(string code = null, Jurisdiction jurisdiction = null)
        {
            var identifier = code ?? ("Generated Subj" + NewEnterpriseId());
            var subjurisdiction = new Subjurisdiction
            {
                SubjurisdictionCode = identifier,
                Jurisdiction = jurisdiction,
                PenaltyAndInterestRateName = "R",
                ContractLongName = "LongName-" + identifier,
                SuitName = "SuitName-" + identifier,
                ContractSortName = "SortName-" + identifier,
                ContractShortName = "ShortName-" + identifier,
                AttorneyFeeRate = .15m,
                SubjurisdictionType = SubjurisdictionType.Other,
                IsClient = true,
                IsSelectForProcessing = true,
                Active = true
            };
            var subjurisdictionCollectionFee = new SubjurisdictionCollectionFee
            {
                CollectionFeeRate = 0.20m,
                EffectiveYear = SuitSystem.Core.Constants.Years.MinDateYear
            };
            subjurisdiction.SubjurisdictionCollectionFees.Add(subjurisdictionCollectionFee);

            return subjurisdiction;
        }

        public static Tract Tract(params Action<Tract>[] initialize)
        {
            var tract = new Tract
            {
                AccountNumber = Guid.NewGuid().ToString()
            };
            foreach (var item in initialize)
            {
                item(tract);
            }
            return tract;
        }

        public static TractCoPlaintiff TractCoPlaintiff()
        {
            var tractCoPlaintiff = new TractCoPlaintiff
            {
                AccountNumber = Guid.NewGuid().ToString(),
                CommonCoPlaintiff = CommonCoPlaintiff()
            };
            return tractCoPlaintiff;
        }

        public static TractPropertyAccount TractPropertyAccount(params Action<TractPropertyAccount>[] initialize)
        {
            var accountNumber = Guid.NewGuid().ToString();
            var jurisdiction = Jurisdiction();
            var tractPropertyAccount = new TractPropertyAccount
            {
                AccountNumber = accountNumber,
                Jurisdiction = jurisdiction,
                EnterprisePropertyAccountId = new EnterprisePropertyAccountId(jurisdiction.JurisdictionCode, accountNumber).ToString()
            };
            foreach (var action in initialize)
            {
                action(tractPropertyAccount);
            }
            return tractPropertyAccount;
        }

        public static TractTaxRecord TractTaxRecord(params Action<TractTaxRecord>[] initialize)
        {
            var tractTaxRecord = new TractTaxRecord
            {
                Subjurisdiction = Subjurisdiction(),
                TaxYear = _taxYear++
            };
            foreach (var item in initialize)
            {
                item(tractTaxRecord);
            }

            return tractTaxRecord;
        }

        public static Hold Hold()
        {
            var hold = new Hold
            {
                Name = "Hold_" + Guid.NewGuid().ToString().Split('_')[0]
            };
            hold.Key = SuitSystem.Core.Domain.Hold.CreateKey(hold.Name);
            return hold;
        }
    }
}