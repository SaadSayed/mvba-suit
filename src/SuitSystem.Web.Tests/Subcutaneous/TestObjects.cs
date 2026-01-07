using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Tests.Core;
using SuitSystem.Tests.Core.Fakes;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;

namespace SuitSystem.Web.Tests.Subcutaneous
{
    public static class TestObjects
    {
        public static Attorney AnyAttorney
        {
            get
            {
                var attorney = TryGetFromCache<Attorney>();
                if (attorney is null)
                {
                    attorney = NewTestObject.Attorney();
                    var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(attorney);
                    if (!alert.IsSuccess())
                    {
                        throw new Exception($"Could not setup {nameof(AnyAttorney)} - " + alert.Text);
                    }
                }

                return attorney;
            }
        }

        public static BankruptcyCourt AnyBankruptcyCourt
        {
            get
            {
                var court = TryGetFromCache<BankruptcyCourt>();
                if (court is null)
                {
                    court = NewTestObject.BankruptcyCourt();
                    var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(court);
                    if (!alert.IsSuccess())
                    {
                        throw new Exception($"Could not setup {nameof(AnyBankruptcyCourt)} - " + alert.Text);
                    }
                }

                return court;
            }
        }

        public static BankruptcyCourt GetOrCreateBankruptcyCourt(State state, string district, string division, string city)
        {
            var bankruptcyCourts = Wrappers.Subcutaneous.Mediator.GetAllBankruptcyCourts();
            var match = bankruptcyCourts.FirstOrDefault(x => x.State == state && x.District == district && x.Division == division);
            if (!(match is null))
            {
                return match;
            }

            var bankruptcyCourt = NewTestObject.BankruptcyCourt(state, district, division, city);
            var alert = Wrappers.Subcutaneous.SaveService.Save(bankruptcyCourt);
            if (!alert.IsSuccess())
            {
                throw new Exception($"Could not setup {nameof(GetOrCreateBankruptcyCourt)} - " + alert.Text);
            }

            return bankruptcyCourt;
        }

        public static Attorney AnyBankruptcySigningAttorney
        {
            get
            {
                var signingAttorney = TryGetFromCache<Attorney>();
                if (signingAttorney is null)
                {
                    signingAttorney = NewTestObject.BankruptcySigningAttorney();
                    var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(signingAttorney);
                    if (!alert.IsSuccess())
                    {
                        throw new Exception($"Could not setup {nameof(AnyBankruptcySigningAttorney)} - " + alert.Text);
                    }
                }

                return signingAttorney;
            }
        }
        public static Hold AnyHold
        {
            get
            {
                var hold = TryGetFromCache<Hold>();
                if (hold is null)
                {
                    hold = NewTestObject.Hold();
                    var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(hold);
                    if (!alert.IsSuccess())
                    {
                        throw new Exception($"Could not setup {nameof(AnyHold)} - " + alert.Text);
                    }
                }

                return hold;
            }
        }
        public static Clerk AnyClerk
        {
            get
            {
                var clerk = TryGetFromCache<Clerk>();
                if (clerk is null)
                {
                    clerk = NewTestObject.Clerk();
                    clerk.County = AnyCounty;
                    var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(clerk);
                    if (!alert.IsSuccess())
                    {
                        throw new Exception($"Could not setup {nameof(AnyClerk)} - " + alert.Text);
                    }
                }

                return clerk;
            }
        }
        public static CommonCoPlaintiff AnyCommonCoPlaintiff => TryGetFromCache<CommonCoPlaintiff>() ?? NewCommonCoPlaintiff;
        public static CoPlaintiffType AnyCoPlaintiffType
        {
            get
            {
                var type = TryGetFromCache<CoPlaintiffType>();
                if (type is null)
                {
                    type = NewTestObject.CoPlaintiffType();
                    Wrappers.Subcutaneous.Repository.Save(type);
                }

                return type;
            }
        }
        public static CommonCoPlaintiffAmountType AnyCommonCoPlaintiffAmountType => TryGetFromCache<CommonCoPlaintiffAmountType>() ?? NewCommonCoPlaintiffAmountType;
        public static County AnyCounty
        {
            get
            {
                var county = TryGetFromCache<County>() ?? GetOrCreateCounty();

                return county;
            }
        }

        public static StateCourt AnyCourt
        {
            get
            {
                var court = TryGetFromCache<StateCourt>();
                if (court is null)
                {
                    court = NewTestObject.StateCourt();
                    var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(court);
                    if (!alert.IsSuccess())
                    {
                        throw new Exception($"Could not setup {nameof(AnyCourt)}- " + alert.Text);
                    }
                }

                return court;
            }
        }

        public static Jurisdiction AnyJurisdiction => TryGetFromCache<Jurisdiction>() ?? GetOrCreateJurisdiction();

        public static LawOfficer AnyLawOfficer
        {
            get
            {
                var lawOfficer = TryGetFromCache<LawOfficer>();
                if (lawOfficer is null)
                {
                    lawOfficer = NewTestObject.LawOfficer();
                    var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(lawOfficer);
                    if (!alert.IsSuccess())
                    {
                        throw new Exception($"Could not setup {nameof(AnyLawOfficer)} - " + alert.Text);
                    }
                }

                return lawOfficer;
            }
        }

        public static LegalAssistant AnyLegalAssistant
        {
            get
            {
                var legalAssistant = TryGetFromCache<LegalAssistant>();
                if (legalAssistant is null)
                {
                    legalAssistant = NewTestObject.LegalAssistant();
                    var alert = Wrappers.Subcutaneous.SaveService.Save(legalAssistant);
                    if (!alert.IsSuccess())
                    {
                        throw new Exception($"Could not setup {nameof(AnyLegalAssistant)} - " + alert.Text);
                    }
                }

                return legalAssistant;
            }
        }

        public static Newspaper AnyNewspaper
        {
            get
            {
                var newspaper = TryGetFromCache<Newspaper>();
                if (newspaper is null)
                {
                    newspaper = NewTestObject.Newspaper();
                    newspaper.County = AnyCounty;
                    var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(newspaper);
                    if (!alert.IsSuccess())
                    {
                        throw new Exception($"Could not setup {nameof(AnyNewspaper)} - " + alert.Text);
                    }
                }

                return newspaper;
            }
        }
        public static Office AnyOffice => TryGetFromCache<Office>() ?? NewOffice;

        public static Subjurisdiction AnySubjurisdiction => TryGetFromCache<Subjurisdiction>() ?? GetNewSubjurisdiction();

        public static User AnyUser
        {
            get
            {
                var result = Wrappers.Subcutaneous.Mediator.Send(new GetAllUsersResolveAliases.Request()).Result;
                return result[new Random().Next(result.Count)];
            }
        }
        public static CommonCoPlaintiff NewCommonCoPlaintiff
        {
            get
            {
                var commonCoPlaintiff = NewTestObject.CommonCoPlaintiff();
                Wrappers.Subcutaneous.Repository.Save(commonCoPlaintiff);
                commonCoPlaintiff.Counties.Add(AnyCounty);
                commonCoPlaintiff.Address = new Address
                {
                    Street = "700 Jeffrey Way",
                    City = "Round Rock",
                    State = State.Texas,
                    ZipCode = "78665",
                    ZipPlus = "2413"
                };
                var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(commonCoPlaintiff);
                if (!alert.IsSuccess())
                {
                    throw new Exception($"Could not setup {nameof(NewCommonCoPlaintiff)} - " + alert.Text);
                }

                return commonCoPlaintiff;
            }
        }
        public static CommonCoPlaintiffAmountType NewCommonCoPlaintiffAmountType
        {
            get
            {
                var commonCoPlaintiffAmountType = NewTestObject.CommonCoPlaintiffAmountType();
                commonCoPlaintiffAmountType.CommonCoPlaintiff = AnyCommonCoPlaintiff;
                var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(commonCoPlaintiffAmountType);
                if (!alert.IsSuccess())
                {
                    throw new Exception($"Could not setup {nameof(NewCommonCoPlaintiffAmountType)} - " + alert.Text);
                }

                return commonCoPlaintiffAmountType;
            }
        }
        public static County NewCounty
        {
            get
            {
                var county = NewTestObject.County();
                county.CollectableJurisdictions.Add(AnyJurisdiction);
                var jurisdiction = TryGetFromCache<Jurisdiction>();
                jurisdiction.FilingCounties.Add(county);
                var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(county);
                if (!alert.IsSuccess())
                {
                    throw new Exception($"Could not setup {nameof(NewCounty)} - " + alert.Text);
                }

                var lawOfficer = NewTestObject.LawOfficer();
                lawOfficer.County = county;
                alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(lawOfficer);
                if (!alert.IsSuccess())
                {
                    throw new Exception($"Could not setup {nameof(NewCounty)} - " + alert.Text);
                }

                return county;
            }
        }

        public static County GetOrCreateCounty(string name = null)
        {
            if (!(name is null))
            {
                var list = Wrappers.Subcutaneous.Mediator.GetAllCounties();
                var match = list.FirstOrDefault(x => x.Name == name);
                if (!(match is null))
                {
                    return match;
                }
            }
            var county = NewTestObject.County(name);
            var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(county);
            if (!alert.IsSuccess())
            {
                throw new Exception($"Could not setup {nameof(GetOrCreateCounty)} - " + alert.Text);
            }

            var jurisdiction = GetOrCreateJurisdiction(county: county);
            county.CollectableJurisdictions.Add(jurisdiction);
            jurisdiction.FilingCounties.Add(county);

            var lawOfficer = NewTestObject.LawOfficer(county);
            alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(lawOfficer);
            if (!alert.IsSuccess())
            {
                throw new Exception($"Could not setup {nameof(GetOrCreateCounty)} - " + alert.Text);
            }

            Wrappers.Subcutaneous.Mediator.GetCountyCache().Add(county);

            return county;
        }

        public static StateCourt GetOrCreateStateCourt(string description = null)
        {
            if (!(description is null))
            {
                var list = Wrappers.Subcutaneous.Mediator.GetAllStateCourts();
                var match = list.FirstOrDefault(x => x.GetCourtDescription() == description);
                if (!(match is null))
                {
                    return match;
                }
            }
            var stateCourt = NewTestObject.StateCourt(
                courtNumber: description is null ? null : description.Contains("County Court At Law") ? description.Contains("County Court At Law No.") ? description.Split(' ').Last() : null : description.Split(' ')[0],
                courtType: description is null ? null : description.Contains("County Court At Law") ? CourtType.CountyCourtAtLaw : CourtType.District);
            var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(stateCourt);
            if (!alert.IsSuccess())
            {
                throw new Exception($"Could not setup {nameof(GetOrCreateStateCourt)} - " + alert.Text);
            }

            return stateCourt;
        }


        public static Hold GetOrCreateHold(string name)
        {
            var cache = Wrappers.Subcutaneous.Mediator.GetHoldCache();
            var hold = new Hold
            {
                Name = name
            };
            hold.Key = Hold.CreateKey(hold.Name);

            var match = cache.TryGet(hold.Key);
            if (!(match is null))
            {
                return match;
            }

            var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(hold);
            if (!alert.IsSuccess())
            {
                throw new Exception($"Could not setup {nameof(GetOrCreateHold)} - " + alert.Text);
            }
            cache.Add(hold);
            var lookup = IoCUtility.GetInstance<IMediator>().Send(new GetUserSelectableHoldsOrderedByPriority.Request()).Result.ToDictionary(x => x.Key);
            if (!lookup.ContainsKey(hold.Key))
            {
                Assert.Fail("Created hold '"+name+"' with key '"+hold.Key+ "' but could not fetch it using GetUserSelectableHoldsOrderedByPriority");
            }


            return hold;
        }

        public static LegalDocument GetOrCreateLegalDocument(DocumentType documentType)
        {
            var legalDocuments = Wrappers.Subcutaneous.Mediator.GetAllLegalDocuments();
            var match = legalDocuments.FirstOrDefault(x => x.DocumentType == documentType);
            if (!(match is null))
            {
                return match;
            }

            var legalDocument = NewTestObject.LegalDocument(documentType);
            var alert = Wrappers.Subcutaneous.SaveService.Save(legalDocument);
            if (!alert.IsSuccess())
            {
                throw new Exception($"Could not setup {nameof(GetOrCreateLegalDocument)} - " + alert.Text);
            }

            return legalDocument;
        }

        public static Jurisdiction GetOrCreateJurisdiction(string code = null, string contractSortName = null, County county = null)
        {
            if (!(code is null))
            {
                var cache = Wrappers.Subcutaneous.Mediator.GetJurisdictionCache();
                var match = cache.TryGet(code);
                if (!(match is null))
                {
                    if (!(contractSortName is null))
                    {
                        match.ContractSortName = contractSortName;
                    }
                    return match;
                }
            }

            if (!(contractSortName is null))
            {
                var jurisdictions = Wrappers.Subcutaneous.Mediator.GetAllJurisdictions();
                var match = jurisdictions.FirstOrDefault(x => x.ContractSortName == contractSortName);
                if (!(match is null))
                {
                    return match;
                }
            }
            var actions = new List<Action<Jurisdiction>>();
            if (!(code is null))
            {
                actions.Add(x => x.JurisdictionCode = code);
            }
            if (!(contractSortName is null))
            {
                actions.Add(x => x.ContractSortName = contractSortName);
            }

            var jurisdiction = NewTestObject.Jurisdiction(actions.ToArray());
            Wrappers.Subcutaneous.Repository.Save(jurisdiction);
            jurisdiction.County = county ?? AnyCounty;
            jurisdiction.SuitContactOffice = AnyOffice;
            jurisdiction.SigningAttorney = AnyAttorney;
            jurisdiction.IsTaxCollectionJurisdiction = true;
            jurisdiction.TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero;
            var entityTypes = JurisdictionEntityType.GetAll().ToArray();
            jurisdiction.EntityType = entityTypes[new Random().Next(entityTypes.Length)];
            jurisdiction.MailingAddress = new Address
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = State.Texas,
                ZipCode = "78665",
                ZipPlus = "2413"
            };
            var alert = Wrappers.Subcutaneous.Mediator.SaveToSqlServer(jurisdiction);
            if (!alert.IsSuccess())
            {
                throw new Exception($"Could not setup {nameof(GetOrCreateJurisdiction)} - " + alert.Text);
            }

            var result = Wrappers.Subcutaneous.Mediator.Send(new UpdateJurisdictionDefault.Request
            {
                Id = jurisdiction.Id.ToString(),
                PayName = "James"
            }).Result;
            if (!result.Alert.IsSuccess())
            {
                throw new Exception($"Could not setup {nameof(GetOrCreateJurisdiction)} JurisdictionDefault - " + result.Alert.Text);
            }

            Wrappers.Subcutaneous.Mediator.GetJurisdictionCache().Add(jurisdiction);

            return jurisdiction;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static Office NewOffice
        {
            get
            {
                var office = NewTestObject.Office();
                Wrappers.Subcutaneous.Repository.Save(office);
                return office;
            }
        }

        public static Subjurisdiction GetNewSubjurisdiction(string code = null, Jurisdiction jurisdiction = null)
        {
            if (code?.Contains('_') ?? false)
            {
                code = code.Split('_').Last();
            }
            var subjurisdictionCache = Wrappers.Subcutaneous.Mediator.GetSubjurisdictionCache();
            if (!(code is null))
            {
                var s = subjurisdictionCache.TryGet(code);
                if (!(s is null))
                {
                    if (!(jurisdiction is null))
                    {
                        s.Jurisdiction.ShouldBeEqualTo(jurisdiction);
                    }

                    return s;
                }
            }

            var itsJurisdiction = jurisdiction ?? AnyJurisdiction;
            var subjurisdiction = NewTestObject.Subjurisdiction(code, itsJurisdiction);
            var alert = Wrappers.Subcutaneous.SaveService.Save(subjurisdiction);
            if (!alert.IsSuccess())
            {
                throw new Exception($"Could not setup {nameof(GetNewSubjurisdiction)} - " + alert.Text);
            }

            subjurisdictionCache.Add(subjurisdiction);
            subjurisdictionCache.TryGet(subjurisdiction.Key).ShouldNotBeNull();
            itsJurisdiction.Subjurisdictions.Add(subjurisdiction);

            return subjurisdiction;
        }

        public static SubcutaneousBatchWrapper NewBatch(string batchName)
        {
            return new SubcutaneousBatchWrapper().AddNewBatch(batchName);
        }

        public static User NewUser()
        {
            var user = new User
            {
                LoginName = Guid.NewGuid().ToString(),
#pragma warning disable 618
                CanChangeBankruptcies = true
#pragma warning restore 618
            };
            Wrappers.Subcutaneous.Repository.Save(user);
            if (Thread.CurrentPrincipal is null)
            {
                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity("test\\" + user.LoginName), null);
            }

            return user;
        }

        private static T TryGetFromCache<T>()
            where T : DomainEntity<T>
        {
            var repository = IoCUtility.GetInstance<IRepository>();
            if (repository is RepositoryShim)
            {
                repository = RepositoryShim.GetRepository();
            }
            if (repository is RepositoryFake repositoryFake)
            {
                return repositoryFake.GetAllNoCheck<T>().FirstOrDefault();
            }
            else
            {
                return repository.GetAll<T>().FirstOrDefault();
            }
        }
    }
}