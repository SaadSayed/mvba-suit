using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Services;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Converters;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.YearTotalsReport;
using SuitSystem.Core.Xpertdoc.Converters;

using TexasCourtFiling.Domain.eFileTexas;
using TexasCourtFiling.Domain.eFileTexas.Messages;

using Address = SuitSystem.Core.Domain.Address;
using AddressWithCounty = SuitSystem.Core.Domain.AddressWithCounty;
using Attorney = SuitSystem.Core.Domain.Attorney;
using Clerk = SuitSystem.Core.Domain.Clerk;
using County = SuitSystem.Core.Domain.County;
using Defendant = SuitSystem.Core.Domain.Defendant;
using Entity = SuitSystem.Core.Domain.Entity;
using GetEFileTexasCourts = SuitSystem.Core.Service.Mediator.GetEFileTexasCourts;
using Hold = SuitSystem.Core.Domain.Hold;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Office = SuitSystem.Core.Domain.Office;
using Party = SuitSystem.Core.Domain.Party;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;
using SubjurisdictionCollectionFee = SuitSystem.Core.Domain.SubjurisdictionCollectionFee;
using SubjurisdictionModel = SuitSystem.Core.Service.SubjurisdictionModel;
using User = SuitSystem.Core.Domain.User;

namespace SuitSystem.Core.Extensions
{
	[NotNull]
	public static class MediatorExtensions
	{
		[NotNull]
		public static Tuple<IHaveUserCredentials, Notification> AuthenticateEFileTexasUser(this IMediator mediator, string userEmail, string userPassword, string description, EFilingApi eFilingApi)
		{
			return mediator.Send(new AuthenticateEFileTexasUser.Request(userEmail, userPassword, description, eFilingApi)).Result;
		}

		[NotNull]
		// ReSharper disable once UnusedParameter.Global
		public static string CombineYearRanges(this IMediator mediator, IEnumerable<string> yearRanges)
		{
			var years = new HashSet<int>();
			foreach (var yearRange in yearRanges)
			{
				var yearsParts = yearRange.Replace(" and ",",").Split(',');
				foreach (var yearPart in yearsParts)
				{
					if (yearPart.IndexOf('-') == -1)
					{
						years.Add(int.Parse(yearPart.Trim()));
					}
					else
					{
						var rangeParts = yearPart.Split('-');
						var start = int.Parse(rangeParts[0].Trim());
						var end = int.Parse(rangeParts[1].Trim());
						for (var year = start; year <= end; year++)
						{
							years.Add(year);
						}
					}
				}
			}

			return years.ToList().GroupNumbersAsText();
		}

		public static bool CopyFile(this IMediator mediator, string from, string to)
		{
			return mediator.Send(new CopyFile.Request(from, to)).Result;
		}

		public static DateTime CurrentDate(this IMediator mediator)
		{
			return mediator.Send(new GetCurrentDateTime.Request()).Result;
		}

		public static DateTime CurrentDateTime(this IMediator mediator)
		{
			return mediator.Send(new GetCurrentDateTime.Request()).Result;
		}

		public static CalculationDate CurrentTaxCalculationDate(this IMediator mediator)
		{
			var currentDate = mediator.Send(new GetCurrentDateTime.Request()).Result;
			return new CalculationDate(year: currentDate.Year, month: currentDate.Month);
		}

		[NotNull]
		public static User CurrentUser(this IMediator mediator)
		{
			return mediator.Send(new GetCurrentUser.Request()).Result;
		}

		[NotNull]
		public static PermissionModel CurrentUserPermissions(this IMediator mediator)
		{
			return mediator.Send(new GetUserPermissionsAngular.Request()).Result;
		}

		public static bool DeleteFile(this IMediator mediator, string filePath)
		{
			return mediator.Send(new DeleteFile.Request(filePath)).Result;
		}

		[NotNull]
		public static Notification DeleteFromSqlServer(this IMediator mediator, CaseFee caseFee)
		{
			return mediator.Send(new DeleteSuitCaseCaseFeeFromSqlServer.Request(caseFee)).Result;
		}

		public static void EnqueueRequestToUpdateServiceContactInfo(this IMediator mediator, Case @case)
		{
			mediator.Send(new QueueUpdateServiceContactInfo.Request(@case)).Wait();
		}

		public static bool FileExists(this IMediator mediator, string filePath)
		{
			return mediator.Send(new CheckWhetherFileExists.Request(filePath)).Result;
		}

		[NotNull]
		public static IEnumerable<Jurisdiction> GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName(this IMediator mediator)
		{
			return mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName.Request()).Result;
		}

		[NotNull]
		public static List<Attorney> GetAllAttorneys(this IMediator mediator)
		{
			return mediator.Send(new GetAllAttorneys.Request()).Result;
		}

		[NotNull]
		public static List<BankruptcyCourt> GetAllBankruptcyCourts(this IMediator mediator)
		{
			return mediator.Send(new GetAllBankruptcyCourts.Request()).Result;
		}

		[NotNull]
		public static List<BankruptcyPacerNameCorrection> GetAllBankruptcyPacerNameCorrections(this IMediator mediator)
		{
			return mediator.Send(new GetAllBankruptcyPacerNameCorrections.Request()).Result;
		}

		[NotNull]
		public static List<Claimant> GetAllClaimants(this IMediator mediator)
		{
			return mediator.Send(new GetAllClaimants.Request()).Result;
		}

		[NotNull]
		public static List<Clerk> GetAllClerks(this IMediator mediator)
		{
			return mediator.Send(new GetAllClerks.Request()).Result;
		}

		[NotNull]
		public static List<RavenReferenceFirm> GetAllReferenceFirms(this IMediator mediator, bool activeOnly = true)
		{
			return mediator.Send(new GetAllReferenceFirms.Request(activeOnly)).Result;
		}

		[NotNull]
		public static List<RavenReferenceFirmAttorney> GetAllReferenceFirmAttorneys(this IMediator mediator, bool activeOnly = true)
		{
			return mediator.Send(new GetAllReferenceFirmAttorneys.Request(activeOnly)).Result;
		}

		[NotNull]
		public static List<CommonBankruptcyAttorney> GetAllCommonBankruptcyAttorneys(this IMediator mediator)
		{
			return mediator.Send(new GetAllCommonBankruptcyAttorneys.Request()).Result;
		}

		[NotNull]
		public static List<CommonBankruptcyTrustee> GetAllCommonBankruptcyTrustees(this IMediator mediator)
		{
			return mediator.Send(new GetAllCommonBankruptcyTrustees.Request()).Result;
		}

		[NotNull]
		public static IList<CommonCoPlaintiff> GetAllCommonCoPlaintiffs(this IMediator mediator)
		{
			return mediator.Send(new GetAllCommonCoPlaintiffs.Request()).Result;
		}

		[NotNull]
		public static IList<CommonDefendant> GetAllCommonDefendants(this IMediator mediator)
		{
			return mediator.Send(new GetAllCommonDefendants.Request()).Result;
		}

		[NotNull]
		public static IList<CommonDefendantForDropDownList> GetAllCommonDefendantsForDropDownList(this IMediator mediator)
		{
			return mediator.Send(new GetAllCommonDefendantsForDropDownList.Request()).Result;
		}

		[NotNull]
		public static IList<CommonServiceParty> GetAllCommonServiceParties(this IMediator mediator)
		{
			return mediator.Send(new GetAllCommonServicePartys.Request()).Result;
		}

		[NotNull]
		public static IList<CommonServicePartyForDropDownList> GetAllCommonServicePartiesForDropDownList(this IMediator mediator)
		{
			return mediator.Send(new GetAllCommonServicePartysForDropDownList.Request()).Result;
		}

		[NotNull]
		public static List<CoPlaintiffType> GetAllCoPlaintiffTypes(this IMediator mediator)
		{
			return mediator.Send(new GetAllCoPlaintiffTypes.Request()).Result;
		}

		[NotNull]
		public static IList<PenaltyAndInterestRate> GetPenaltyAndInterestRatesByName(this IMediator mediator, [NotNull] string name)
		{
			return mediator.GetPenaltyAndInterestRateCache().GetByName(name);
		}

		[NotNull]
        public static PenaltyAndInterestRateCache GetPenaltyAndInterestRateCache(this IMediator mediator)
		{
			return nameof(PenaltyAndInterestRateCache).TryGetFromSessionStorage(() => new PenaltyAndInterestRateCache(mediator));
		}

		[NotNull]
		public static IList<County> GetAllCounties(this IMediator mediator, Func<County, object> orderBy = null)
		{
			return mediator.Send(new GetAllCounties.Request(orderBy)).Result;
		}

		[NotNull]
		public static IList<RavenCounty> GetAllCountiesForList(this IMediator mediator, Func<RavenCounty, object> orderBy = null)
		{
			return mediator.Send(new GetAllCountiesForList.Request(orderBy)).Result;
		}

		[CanBeNull]
		public static EFileTexasSettings TryGetEFileTexasSettings(this IMediator mediator)
		{
			return mediator.Send(new GetAllEFileTexasSettings.Request()).Result.FirstOrDefault();
        }

		[NotNull]
		public static EFilingApi GetEFilingApi(this IMediator mediator, County filingCounty = null)
		{
            if (!(filingCounty?.EFilingApi is null))
            {
                return filingCounty.EFilingApi;
            }
			return mediator.TryGetEFileTexasSettings()?.EFilingApi ?? EFilingApi.EFileTexas;
        }

        [CanBeNull]
        public static EFileTexasPaymentAccount TryGetPaymentAccountForCourt(this IMediator mediator, string courtCode)
        {
            return mediator.Send(new GetPaymentAccountForCourt.Request(courtCode)).Result;
        }

        [NotNull]
		public static List<Entity> GetAllEntitiesOrderedByContractLongName(this IMediator mediator)
		{
			return mediator.Send(new GetAllEntitiesOrderedByContractLongName.Request()).Result;
		}

		[NotNull]
		public static List<USAttorney> GetAllUsAttorneys(this IMediator mediator)
		{
			return mediator.Send(new GetAllUsAttorneys.Request()).Result;
		}

		[NotNull]
		public static List<RavenForm> GetAllForms(this IMediator mediator)
		{
			return mediator.Send(new GetAllForms.Request()).Result;
		}

		[NotNull]
		public static IList<Hold> GetAllHolds(this IMediator mediator, Func<Hold, object> orderBy = null)
		{
			return mediator.Send(new GetAllHolds.Request(orderBy)).Result;
		}

		[NotNull]
		public static HoldCache GetHoldCache(this IMediator mediator, bool fetchMissing=true)
		{
			var holdCache = nameof(HoldCache).TryGetFromSessionStorage(() => new HoldCache(mediator, fetchMissing));
			return holdCache;
		}

		[NotNull]
		public static IReadOnlyList<Jurisdiction> GetAllJurisdictions(this IMediator mediator)
		{
			return mediator.Send(new GetAllJurisdictions.Request()).Result;
		}

		[NotNull]
		public static JurisdictionCache GetJurisdictionCache(this IMediator mediator)
		{
			var jurisdictionCache = nameof(JurisdictionCache).TryGetFromSessionStorage(() => new JurisdictionCache(mediator));
			return jurisdictionCache;
		}

		[NotNull]
		public static CountyCache GetCountyCache(this IMediator mediator)
		{
			var countyCache = nameof(CountyCache).TryGetFromSessionStorage(() => new CountyCache(mediator));
			return countyCache;
		}

		[NotNull]
		public static IEnumerable<LawOfficer> GetAllLawOfficers(this IMediator mediator)
		{
			return mediator.Send(new GetAllLawOfficers.Request()).Result;
		}

		[NotNull]
		public static IEnumerable<LegalAssistant> GetAllLegalAssistants(this IMediator mediator)
		{
			return mediator.Send(new GetAllLegalAssistants.Request()).Result;
		}

		[NotNull]
		public static IEnumerable<LegalDocument> GetAllLegalDocuments(this IMediator mediator)
		{
			return mediator.Send(new GetAllLegalDocuments.Request()).Result;
		}

		[NotNull]
		public static IEnumerable<RavenLetterTemplate> GetAllLetterTemplates(this IMediator mediator)
		{
			return mediator.Send(new GetAllLetterTemplates.Request()).Result;
		}

		[NotNull]
		public static IEnumerable<Newspaper> GetAllNewspapers(this IMediator mediator)
		{
			return mediator.Send(new GetAllNewspapers.Request()).Result;
		}

		[NotNull]
		public static IEnumerable<Office> GetAllOffices(this IMediator mediator)
		{
			return mediator.Send(new GetAllOffices.Request()).Result;
		}
        
		[NotNull]
		public static List<Sale> GetAllSales(this IMediator mediator)
		{
			return mediator.Send(new GetAllSales.Request()).Result;
		}

		[NotNull]
		public static List<SchoolDistrict> GetAllSchoolDistricts(this IMediator mediator)
		{
			return mediator.Send(new GetAllSchoolDistricts.Request()).Result;
		}

		[NotNull]
		public static List<Setting> GetAllSettings(this IMediator mediator)
		{
			return mediator.Send(new GetAllSettings.Request()).Result;
		}

		[NotNull]
		public static IList<StateCourt> GetAllStateCourts(this IMediator mediator, bool showZeroDistrictCourt=false)
		{
			return mediator.Send(new GetAllStateCourts.Request(showZeroDistrictCourt)).Result;
		}
		[NotNull]
		public static IList<StateCourtForDropDownList> GetAllStateCourtsForDropDownList(this IMediator mediator, bool showZeroDistrictCourt=false)
		{
			return mediator.Send(new GetAllStateCourtsForDropDownList.Request(showZeroDistrictCourt)).Result;
		}

		[NotNull]
		public static List<Subjurisdiction> GetAllSubjurisdictions(this IMediator mediator, Func<Subjurisdiction, object> orderBy = null)
		{
			return mediator.Send(new GetAllSubjurisdictions.Request(orderBy)).Result;
		}

		[NotNull]
		public static SubjurisdictionCache GetSubjurisdictionCache(this IMediator mediator)
		{
			var subjurisdictionCache = nameof(SubjurisdictionCache).TryGetFromSessionStorage(() => new SubjurisdictionCache(mediator));
			return subjurisdictionCache;
		}

		[NotNull]
		public static FileDownloadInfo GetAndDeleteFileDownloadInfoStoredInSession(this IMediator mediator, string key)
		{
			return mediator.Send(new GetAndDeleteFileDownloadInfoStoredInSession.Request(key)).Result;
        }

        [NotNull]
        public static Answer GetAnswer(this IMediator mediator, string answerId)
        {
            var (answer, _) = TryGetAnswerOrAlert(mediator, answerId);
            if (answer is null)
            {
                throw new ArgumentException($"{nameof(GetAnswer)} received unchecked parameter '{answerId}'");
            }
            return answer;
        }

        [CanBeNull]
        private static Answer TryGetAnswer(this IMediator mediator, int answerId)
		{
			return mediator.Send(new TryGetSuitCaseDefendantCitationAnswerById.Request(answerId)).Result;
		}

        [NotNull]
        public static Tuple<Answer, Alert> TryGetAnswerOrAlert(this IMediator mediator, string answerId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetAnswer, answerId);
        }

        [NotNull]
		public static string GetApplicationConfigurationSetting(this IMediator mediator, string key)
		{
			var applicationConfigurationSetting = mediator.Send(new GetApplicationConfigurationSetting.Request(key)).Result;
			return applicationConfigurationSetting;
		}

		[NotNull]
		public static Attorney GetAttorney(this IMediator mediator, int attorneyId)
		{
			return mediator.Send(new GetAttorneyById.Request(attorneyId)).Result;
		}

		[CanBeNull]
		public static Attorney TryGetAttorney(this IMediator mediator, string key)
		{
			return mediator.Send(new TryGetAttorneyByKeyResolveAlias.Request(key, false)).Result;
		}

		[CanBeNull]
		public static Attorney TryGetAttorneyResolveAlias(this IMediator mediator, string key)
		{
			return mediator.Send(new TryGetAttorneyByKeyResolveAlias.Request(key)).Result;
		}

		[CanBeNull]
		public static User TryGetUserByAlias(this IMediator mediator, string key)
		{
			return mediator.Send(new TryGetUserByAlias.Request(key)).Result;
		}

		[NotNull]
		public static BankruptcyAttorney GetBankruptcyAttorney(this IMediator mediator, int bankruptcyAttorneyId)
		{
			return mediator.Send(new GetBankruptcyAttorneyById.Request(bankruptcyAttorneyId)).Result;
		}

		[NotNull]
		public static BankruptcyCase GetBankruptcyCase(this IMediator mediator, int bankruptcyCaseId)
		{
			return mediator.Send(new GetBankruptcyCaseById.Request(bankruptcyCaseId)).Result;
        }

        [NotNull]
        public static BankruptcyPacerNameCorrection GetBankruptcyPacerNameCorrection(this IMediator mediator, string bankruptcyPacerNameCorrectionId)
        {
            var (bankruptcyPacerNameCorrection, _) = TryGetBankruptcyPacerNameCorrectionOrAlert(mediator, bankruptcyPacerNameCorrectionId);
            if (bankruptcyPacerNameCorrection is null)
            {
                throw new ArgumentException($"{nameof(GetBankruptcyPacerNameCorrection)} received unchecked parameter '{bankruptcyPacerNameCorrectionId}'");
            }
            return bankruptcyPacerNameCorrection;
        }

        [NotNull]
		public static BankruptcyPacerNameCorrection GetBankruptcyPacerNameCorrection(this IMediator mediator, int bankruptcyPacerNameCorrectionId)
		{
			return mediator.Send(new GetBankruptcyCasePacerNameCorrectionById.Request(bankruptcyPacerNameCorrectionId)).Result;
		}

		[CanBeNull]
        private static BankruptcyPacerNameCorrection TryGetBankruptcyPacerNameCorrection(this IMediator mediator, int bankruptcyPacerNameCorrectionId)
		{
			return mediator.Send(new TryGetBankruptcyPacerNameCorrectionById.Request(bankruptcyPacerNameCorrectionId)).Result;
		}

        [NotNull]
        public static Tuple<BankruptcyPacerNameCorrection, Alert> TryGetBankruptcyPacerNameCorrectionOrAlert(this IMediator mediator, string bankruptcyPacerNameCorrectionId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetBankruptcyPacerNameCorrection, bankruptcyPacerNameCorrectionId);
        }

        [NotNull]
		public static BankruptcyPropertyAccount GetBankruptcyPropertyAccount(this IMediator mediator, int bankruptcyPropertyAccountId)
		{
			return mediator.Send(new GetBankruptcyCasePropertyAccountById.Request(bankruptcyPropertyAccountId)).Result;
		}

		[NotNull]
		public static BankruptcyTract GetBankruptcyTract(this IMediator mediator, int bankruptcyTractId)
		{
			return mediator.Send(new GetBankruptcyCaseTractById.Request(bankruptcyTractId)).Result;
		}

		[CanBeNull]
		public static RavenBatch TryGetBatch(this IMediator mediator, [NotNull] string batchKey)
		{
			return mediator.Send(new TryGetBatchByKey.Request(batchKey)).Result;
		}

        [NotNull]
        public static Tuple<RavenBatch, Alert> TryGetBatchOrAlert(this IMediator mediator, string batchKey)
        {
            if (string.IsNullOrEmpty(batchKey))
            {
                return new Tuple<RavenBatch, Alert>(null, Alert.GetIdInvalidForTypeAlert<RavenBatch>(""));
            }

            var batch = TryGetBatch(mediator, batchKey);
            if (batch is null)
            {
                return new Tuple<RavenBatch, Alert>(null, Alert.GetIdInvalidForTypeAlert<RavenBatch>(batchKey));
            }
            return new Tuple<RavenBatch, Alert>(batch, null);
        }


        [NotNull]
		public static CacheService GetCacheService(this IMediator mediator)
		{
			return mediator.Send(new GetCacheService.Request()).Result;
		}

		[CanBeNull]
        public static RavenSuitCase TryGetSuitCaseFromRavenDb(this IMediator mediator, string caseIdentifier)
        {
            var (@case, _) = TryGetCaseOrAlert(mediator, caseIdentifier);
            if (@case is null)
            {
                return null;
            }
			return mediator.TryGetSuitCaseFromRavenDb(@case.Id);
		}

		[CanBeNull]
        public static RavenSuitCase TryGetSuitCaseFromRavenDb(this IMediator mediator, int caseId)
		{
			return mediator.Send(new TryGetSuitCaseFromRavenDb.Request(caseId)).Result;
		}

		[CanBeNull]
        public static RavenBankruptcyCase TryGetBankruptcyCaseFromRavenDb(this IMediator mediator, int bankruptcyCaseId)
		{
			return mediator.Send(new TryGetBankruptcyCaseFromRavenDb.Request(bankruptcyCaseId)).Result;
		}

		[CanBeNull]
		// ReSharper disable once MemberCanBePrivate.Global
		public static RavenReferenceFirm TryGetReferenceFirm(this IMediator mediator, RavenControlNumber ravenControlNumber)
		{
			if (ravenControlNumber is null || !ravenControlNumber.HasControlNumber)
			{
				return null;
			}
			return mediator.Send(new TryGetRavenReferenceFirmFromRavenDb.Request(ravenControlNumber)).Result;
		}

		[CanBeNull]
		public static RavenReferenceFirm TryGetReferenceFirm(this IMediator mediator, string controlNumber)
		{
			return TryGetReferenceFirm(mediator, new RavenControlNumber(controlNumber));
		}

		[CanBeNull]
		// ReSharper disable once MemberCanBePrivate.Global
		public static RavenReferenceFirmLocation TryGetReferenceFirmLocation(this IMediator mediator, RavenControlNumber ravenControlNumber)
		{
			if (ravenControlNumber is null || !ravenControlNumber.HasControlNumber)
			{
				return null;
			}
			return mediator.Send(new TryGetRavenReferenceFirmLocationFromRavenDb.Request(ravenControlNumber)).Result;
		}

		[CanBeNull]
		public static RavenReferenceFirmLocation TryGetReferenceFirmLocation(this IMediator mediator, string controlNumber)
		{
			return TryGetReferenceFirmLocation(mediator, new RavenControlNumber(controlNumber));
		}

		[CanBeNull]
		public static RavenReferenceFirmAttorney TryGetReferenceFirmAttorney(this IMediator mediator, string barNumber)
		{
			return mediator.Send(new TryGetRavenReferenceFirmAttorneyFromRavenDb.Request(barNumber)).Result;
		}

		[NotNull]
		public static Case GetSuitCase(this IMediator mediator, int caseId)
		{
			return mediator.Send(new GetSuitCaseById.Request(caseId)).Result;
		}

        [NotNull]
        public static Case GetSuitCase(this IMediator mediator, string caseIdentifier)
        {
            var (@case, _) = TryGetCaseOrAlert(mediator, caseIdentifier);
            if (@case is null)
            {
                throw new ArgumentException($"{nameof(GetSuitCase)} received unchecked parameter '{caseIdentifier}'");
            }
            return @case;
        }


        [CanBeNull]
        public static Case TryGetSuitCase(this IMediator mediator, int caseId)
        {
            return mediator.Send(new TryGetSuitCaseById.Request(caseId)).Result;
        }

        [CanBeNull]
		public static Case TryGetSuitCase(this IMediator mediator, string caseIdentifier)
        {
            var (@case, _) = TryGetCaseOrAlert(mediator, caseIdentifier);
			return @case;
		}

        [NotNull]
        public static Tuple<Case, Alert> TryGetCaseOrAlert(this IMediator mediator, string caseIdOrControlNumberOrCauseNumber)
        {
            if (caseIdOrControlNumberOrCauseNumber is null)
            {
                return new Tuple<Case, Alert>(null, Alert.GetIdInvalidForTypeAlert<Case>(""));
            }
            if (int.TryParse(caseIdOrControlNumberOrCauseNumber, out var caseId))
            {
                var @case = mediator.Send(new TryGetSuitCaseById.Request(caseId)).Result;
                if (!(@case is null))
                {
                    return new Tuple<Case, Alert>(@case, null);
                }
            }
            var controlNumberOrCauseNumber = caseIdOrControlNumberOrCauseNumber;
            var case2 = mediator.Send(new TryGetSuitCaseByControlNumber.Request(controlNumberOrCauseNumber)).Result;
            if (!(case2 is null))
            {
                return new Tuple<Case, Alert>(case2, null);
            }

            var case3 = mediator.Send(new TryGetSuitCaseByCauseNumber.Request(controlNumberOrCauseNumber)).Result;
            if (!(case3 is null))
            {
                return new Tuple<Case, Alert>(case3, null);
            }

            return new Tuple<Case, Alert>(null, Alert.GetIdInvalidForTypeAlert<Case>(caseIdOrControlNumberOrCauseNumber));
        }

        [NotNull]
		public static Case GetCaseByControlNumber(this IMediator mediator, string controlNumber)
		{
			return mediator.Send(new GetSuitCaseByControlNumber.Request(controlNumber)).Result;
		}

        [NotNull]
        public static CaseFee GetCaseFee(this IMediator mediator, string caseFeeId)
        {
            var (caseFee, _) = TryGetCaseFeeOrAlert(mediator, caseFeeId);
            if (caseFee is null)
            {
                throw new ArgumentException($"{nameof(GetCaseFee)} received unchecked parameter '{caseFeeId}'");
            }
            return caseFee;
        }

        [CanBeNull]
        private static CaseFee TryGetCaseFee(this IMediator mediator, int caseFeeId)
		{
			return mediator.Send(new TryGetSuitCaseCaseFeeById.Request(caseFeeId)).Result;
		}

        [NotNull]
        public static Tuple<CaseFee, Alert> TryGetCaseFeeOrAlert(this IMediator mediator, string caseFeeId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetCaseFee, caseFeeId);
        }

        /// <summary>
        ///     updates Party EFileTexasGuid(s)
        /// </summary>
        [NotNull]
		public static Tuple<EFileTexasCase, Notification> GetCaseFromEFileTexas(this IMediator mediator, Case @case)
		{
			return mediator.Send(new GetSuitCase.Request(@case)).Result;
		}

		[NotNull]
		public static CaseSet GetCaseSet(this IMediator mediator, int caseSetId)
		{
			return mediator.Send(new GetCaseSetById.Request(caseSetId)).Result;
		}

		[CanBeNull]
		public static CaseSet TryGetCaseSet(this IMediator mediator, int caseSetId)
		{
			return mediator.Send(new TryGetCaseSetById.Request(caseSetId)).Result;
		}

		[NotNull]
		public static Claimant GetClaimant(this IMediator mediator, int claimantId)
		{
			return mediator.Send(new GetBankruptcyCaseClaimantById.Request(claimantId)).Result;
		}

		[NotNull]
		public static Clerk GetClerk(this IMediator mediator, int clerkId)
		{
			return mediator.Send(new GetClerkById.Request(clerkId)).Result;
        }

        [NotNull]
        public static Clerk GetClerk(this IMediator mediator, string clerkId)
        {
            var (clerk, _) = TryGetClerkOrAlert(mediator, clerkId);
            if (clerk is null)
            {
                throw new ArgumentException($"{nameof(GetClerk)} received unchecked parameter '{clerkId}'");
            }
            return clerk;
        }

        [CanBeNull]
        public static Clerk TryGetClerk(this IMediator mediator, int clerkId)
		{
			return mediator.Send(new TryGetClerkById.Request(clerkId)).Result;
		}
        
        [NotNull]
        public static Tuple<Clerk, Alert> TryGetClerkOrAlert(this IMediator mediator, string clerkId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetClerk, clerkId);
        }

        [CanBeNull]
        public static RavenLetterTemplate TryGetLetterTemplate(this IMediator mediator, string letterTemplateControlNumber)
		{
			return mediator.Send(new TryGetLetterTemplate.Request(letterTemplateControlNumber)).Result;
        }

        [NotNull]
        public static CommonBankruptcyAttorney GetCommonBankruptcyAttorney(this IMediator mediator, string commonBankruptcyAttorneyId)
        {
            var (commonBankruptcyAttorney, _) = TryGetCommonBankruptcyAttorneyOrAlert(mediator, commonBankruptcyAttorneyId);
            if (commonBankruptcyAttorney is null)
            {
                throw new ArgumentException($"{nameof(GetCommonBankruptcyAttorney)} received unchecked parameter '{commonBankruptcyAttorneyId}'");
            }
            return commonBankruptcyAttorney;
        }

        [CanBeNull]
        private static CommonBankruptcyAttorney TryGetCommonBankruptcyAttorney(this IMediator mediator, int commonBankruptcyAttorneyId)
		{
			return mediator.Send(new TryGetCommonBankruptcyAttorneyById.Request(commonBankruptcyAttorneyId)).Result;
		}

        [NotNull]
        public static Tuple<CommonBankruptcyAttorney, Alert> TryGetCommonBankruptcyAttorneyOrAlert(this IMediator mediator, string commonBankruptcyAttorneyId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetCommonBankruptcyAttorney, commonBankruptcyAttorneyId);
        }

        [NotNull]
        public static CommonBankruptcyTrustee GetCommonBankruptcyTrustee(this IMediator mediator, string commonBankruptcyTrusteeId)
        {
            var (commonBankruptcyTrustee, _) = TryGetCommonBankruptcyTrusteeOrAlert(mediator, commonBankruptcyTrusteeId);
            if (commonBankruptcyTrustee is null)
            {
                throw new ArgumentException($"{nameof(GetCommonBankruptcyTrustee)} received unchecked parameter '{commonBankruptcyTrusteeId}'");
            }
            return commonBankruptcyTrustee;
        }

        [CanBeNull]
        private static CommonBankruptcyTrustee TryGetCommonBankruptcyTrustee(this IMediator mediator, int commonBankruptcyTrusteeId)
		{
			return mediator.Send(new TryGetCommonBankruptcyTrusteeById.Request(commonBankruptcyTrusteeId)).Result;
		}

        [NotNull]
        public static Tuple<CommonBankruptcyTrustee, Alert> TryGetCommonBankruptcyTrusteeOrAlert(this IMediator mediator, string commonBankruptcyTrusteeId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetCommonBankruptcyTrustee, commonBankruptcyTrusteeId);
        }

        [NotNull]
		public static CommonCoPlaintiff GetCommonCoPlaintiff(this IMediator mediator, int commonCoPlaintiffId)
		{
			return mediator.Send(new GetCommonCoPlaintiffById.Request(commonCoPlaintiffId)).Result;
		}

		[NotNull]
		public static CommonDefendant GetCommonDefendant(this IMediator mediator, int commonDefendantId)
		{
			return mediator.Send(new GetCommonDefendantById.Request(commonDefendantId)).Result;
        }

        [NotNull]
        public static CommonDefendantFile GetCommonDefendantFile(this IMediator mediator, string commonDefendantFileId)
        {
            var (commonDefendantFile, _) = TryGetCommonDefendantFileOrAlert(mediator, commonDefendantFileId);
            if (commonDefendantFile is null)
            {
                throw new ArgumentException($"{nameof(GetCommonDefendantFile)} received unchecked parameter '{commonDefendantFileId}'");
            }
            return commonDefendantFile;
        }

        [CanBeNull]
        public static CommonDefendantFile TryGetCommonDefendantFile(this IMediator mediator, int commonDefendantFileId)
		{
			return mediator.Send(new TryGetCommonDefendantFileById.Request(commonDefendantFileId)).Result;
		}

        [NotNull]
        public static Tuple<CommonDefendantFile, Alert> TryGetCommonDefendantFileOrAlert(this IMediator mediator, string commonDefendantFileId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetCommonDefendantFile, commonDefendantFileId);
        }

        [NotNull]
        public static CommonDefendant GetCommonDefendant(this IMediator mediator, string commonDefendantId)
        {
            var (commonDefendant, _) = TryGetCommonDefendantOrAlert(mediator, commonDefendantId);
            if (commonDefendant is null)
            {
                throw new ArgumentException($"{nameof(GetCommonDefendant)} received unchecked parameter '{commonDefendantId}'");
            }
            return commonDefendant;
        }

        [CanBeNull]
        private static CommonDefendant TryGetCommonDefendant(this IMediator mediator, int commonDefendantId)
		{
			return mediator.Send(new TryGetCommonDefendantById.Request(commonDefendantId)).Result;
		}

        [NotNull]
        public static Tuple<CommonDefendant, Alert> TryGetCommonDefendantOrAlert(this IMediator mediator, string commonDefendantId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetCommonDefendant, commonDefendantId);
        }

        [NotNull]
        public static USAttorney GetUsAttorney(this IMediator mediator, string usAttorneyId)
        {
            var (federalAttorney, _) = TryGetUsAttorneyOrAlert(mediator, usAttorneyId);
            if (federalAttorney is null)
            {
                throw new ArgumentException($"{nameof(GetUsAttorney)} received unchecked parameter '{usAttorneyId}'");
            }
            return federalAttorney;
        }

        [CanBeNull]
		public static USAttorney TryGetUsAttorney(this IMediator mediator, int usAttorneyId)
		{
			return mediator.Send(new TryGetUsAttorneyById.Request(usAttorneyId)).Result;
		}

        [NotNull]
        public static Tuple<USAttorney, Alert> TryGetUsAttorneyOrAlert(this IMediator mediator, string usAttorneyId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetUsAttorney, usAttorneyId);
        }

		[NotNull]
		public static CoPlaintiffType GetCoPlaintiffType(this IMediator mediator, int coPlaintiffTypeId)
		{
			return mediator.Send(new GetCoPlaintiffTypeById.Request(coPlaintiffTypeId)).Result;
		}

		[NotNull]
		public static Tuple<bool,Notification> GetCourtAllowsFilingIntoNonIndexedCase(this IMediator mediator, string courtCode)
		{
			return mediator.Send(new GetCourtAllowsFilingIntoNonIndexedCase.Request(courtCode)).Result;
		}

		[NotNull]
		public static Tuple<PolicyResponse,Notification> GetCourtPolicy(this IMediator mediator, string courtCode, bool ignoreCache=false)
		{
			return mediator.Send(new GetCourtPolicy.Request(courtCode, ignoreCache)).Result;
		}

		[CanBeNull]
		public static Dataload TryGetDataload(this IMediator mediator, string dataloadKey)
		{
			return mediator.Send(new GetDataloadByKey.Request(dataloadKey)).Result;
		}

		[NotNull]
		public static string GetDataloadKey(this IMediator mediator, string jurisdictionKey)
		{
			return GetDataloadKey(mediator, jurisdictionKey, mediator.CurrentDateTime());
		}

		[NotNull]
		// ReSharper disable once UnusedParameter.Global
		public static string GetDataloadKey(this IMediator mediator, string jurisdictionKey, DateTime? dateTime)
		{
			return $"{jurisdictionKey}_{dateTime:yyyyMMdd_HHmmss}";
		}

		[NotNull]
		public static Defendant GetDefendant(this IMediator mediator, int defendantId)
		{
			return mediator.Send(new GetSuitCaseDefendantById.Request(defendantId)).Result;
		}

		[NotNull]
		public static EFileTexasCaseFilingEnvelope GetEFileTexasCaseFilingEnvelope(this IMediator mediator, int envelopeId)
		{
			return mediator.Send(new GetEFileTexasCaseFilingEnvelopeById.Request(envelopeId)).Result;
        }


        [NotNull]
        public static EFileTexasCaseFilingEnvelope GetEFileTexasCaseFilingEnvelope(this IMediator mediator, string envelopeId)
        {
            var (eFileTexasCaseFilingEnvelope, _) = TryGetEFileTexasCaseFilingEnvelopeOrAlert(mediator, envelopeId);
            if (eFileTexasCaseFilingEnvelope is null)
            {
                throw new ArgumentException($"{nameof(GetEFileTexasCaseFilingEnvelope)} received unchecked parameter '{envelopeId}'");
            }
            return eFileTexasCaseFilingEnvelope;
        }

        [CanBeNull]
        private static EFileTexasCaseFilingEnvelope TryGetEFileTexasCaseFilingEnvelope(this IMediator mediator, int envelopeId)
		{
			return mediator.Send(new TryGetEFileTexasCaseFilingEnvelopeById.Request(envelopeId)).Result;
		}

        [NotNull]
        public static Tuple<EFileTexasCaseFilingEnvelope, Alert> TryGetEFileTexasCaseFilingEnvelopeOrAlert(this IMediator mediator, string envelopeId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetEFileTexasCaseFilingEnvelope, envelopeId);
        }

        [NotNull]
		public static Tuple<IList<CourtInfo>, Notification> GetEFileTexasCourtList(this IMediator mediator)
		{
			return mediator.Send(new GetEFileTexasCourts.Request()).Result;
		}

		[NotNull]
		public static EFileTexasDocument GetEFileTexasDocument(this IMediator mediator, int id)
		{
			return mediator.Send(new GetEFileTexasDocumentById.Request(id)).Result;
		}

		[NotNull]
		public static EFileTexasDocumentFiling GetEFileTexasDocumentFiling(this IMediator mediator, int eFileTexasDocumentFilingId)
		{
			return mediator.Send(new GetEFileTexasDocumentFilingById.Request(eFileTexasDocumentFilingId)).Result;
        }

        public static EFileTexasDocumentFiling GetEFileTexasDocumentFiling(this IMediator mediator, string eFileTexasDocumentFilingId)
        {
            var (eFileTexasDocumentFiling, _) = TryGetEFileTexasDocumentFilingOrAlert(mediator, eFileTexasDocumentFilingId);
            if (eFileTexasDocumentFiling is null)
            {
                throw new ArgumentException($"{nameof(GetEFileTexasDocumentFiling)} received unchecked parameter '{eFileTexasDocumentFilingId}'");
            }
            return eFileTexasDocumentFiling;
        }

        [CanBeNull]
        public static EFileTexasDocumentFiling TryGetEFileTexasDocumentFiling(this IMediator mediator, int eFileTexasDocumentFilingId)
        {
            return mediator.Send(new TryGetSuitCaseEnvelopeEFileTexasDocumentFilingById.Request(eFileTexasDocumentFilingId)).Result;
        }

        [NotNull]
        public static Tuple<EFileTexasDocumentFiling, Alert> TryGetEFileTexasDocumentFilingOrAlert(this IMediator mediator, string eFileTexasDocumentFilingId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetEFileTexasDocumentFiling, eFileTexasDocumentFilingId);
        }

        [NotNull]
		public static EnterprisePropertyAccount GetEnterprisePropertyAccount(this IMediator mediator, string checkedEnterprisePropertyAccountId)
        {
            return mediator.GetEnterprisePropertyAccountsInOrder(new[] { checkedEnterprisePropertyAccountId }, false).First();
		}

        [CanBeNull]
		public static EnterprisePropertyAccount TryGetEnterprisePropertyAccount(this IMediator mediator, string enterprisePropertyAccountId, bool searchIfLoadFails = true)
        {
            return mediator.GetEnterprisePropertyAccountsInOrder(new[] { enterprisePropertyAccountId }, searchIfLoadFails).FirstOrDefault();
		}

		[NotNull]
		public static IEnumerable<EnterprisePropertyAccount> GetEnterprisePropertyAccountsInOrder(this IMediator mediator, IList<string> enterprisePropertyAccountIds, bool searchIfLoadFails=true)
		{
            // tries to load, if that fails tries to search by jurisdiction and account number extracted from the id
			return mediator.Send(new GetEnterprisePropertyAccountsInOrder.Request(enterprisePropertyAccountIds, searchIfLoadFails)).Result;
		}

		[NotNull]
		public static Entity GetEntity(this IMediator mediator, int id)
		{
			return mediator.Send(new GetEntityById.Request(id)).Result;
		}

		[CanBeNull]
		public static T TryGetEntryFromSession<T>(this IMediator mediator, string key)
		{
			var result = mediator.Send(new TryGetEntryFromSession.Request(key)).Result;
			return (T)result;
        }

        [NotNull]
		public static Tuple<IList<SimpleEFileTexasCode>, Notification> GetFilingCodes(this IMediator mediator, string courtCode, string caseCategoryCode, string caseTypeCode, EFileTexasFilingType filingType)
		{
			return mediator.Send(new GetFilingCodes.Request(courtCode, caseCategoryCode, caseTypeCode, filingType)).Result;
		}

		[CanBeNull]
		public static RavenForm TryGetForm(this IMediator mediator, string formId)
		{
			return mediator.Send(new TryGetFormById.Request(formId)).Result;
        }

        [NotNull]
        public static RavenCommonClaimsAgent GetCommonClaimsAgent(this IMediator mediator, string bankruptcyClaimsAgentId)
        {
            var agent = TryGetCommonClaimsAgent(mediator, bankruptcyClaimsAgentId);
            if (agent is null)
            {
                throw new ArgumentException($"{nameof(GetCommonClaimsAgent)} received unchecked parameter '{bankruptcyClaimsAgentId}'");
            }
            return agent;
        }

        [CanBeNull]
        public static RavenCommonClaimsAgent TryGetCommonClaimsAgent(this IMediator mediator, [NotNull] string bankruptcyClaimsAgentId)
        {
            var result = mediator.Send(new TryGetCommonClaimsAgentById.Request(bankruptcyClaimsAgentId)).Result;
            return result;
        }

        [NotNull]
        public static IList<RavenCommonClaimsAgent> GetAllCommonClaimsAgents(this IMediator mediator)
        {
            return mediator.Send(new GetAllCommonClaimsAgents.Request()).Result;
        }

        [NotNull]
        public static Jurisdiction GetJurisdiction(this IMediator mediator, string jurisdictionKey)
        {
            return mediator.Send(new GetJurisdictionByKey.Request(jurisdictionKey)).Result; // don't use the cache
        }

        [NotNull]
        public static Jurisdiction GetJurisdiction(this IMediator mediator, int jurisdictionId)
        {
            return mediator.GetJurisdictionCache().Get(jurisdictionId);
        }

        [CanBeNull]
        public static Jurisdiction TryGetJurisdiction(this IMediator mediator, Identifier identifier)
		{
			if (identifier.HasId)
			{
				return TryGetJurisdiction(mediator, identifier.Id);
            }
            return TryGetJurisdiction(mediator, identifier.Key);
        }

        [CanBeNull]
        public static Jurisdiction TryGetJurisdiction(this IMediator mediator, string jurisdictionKey)
        {
            if (string.IsNullOrEmpty(jurisdictionKey))
            {
                return null;
            }
            return mediator.GetJurisdictionCache().TryGet(jurisdictionKey);
        }

        [CanBeNull]
		public static Jurisdiction TryGetJurisdiction(this IMediator mediator, int jurisdictionId)
		{
			return mediator.GetJurisdictionCache().TryGet(jurisdictionId);
		}

        [NotNull]
        public static Tuple<Jurisdiction, Alert> TryGetJurisdictionOrAlert(this IMediator mediator, string jurisdictionIdOrKey)
        {
            return TryGetObjectByIntIdOrKeyOrAlert(mediator, TryGetJurisdiction, jurisdictionIdOrKey);
        }

        [NotNull]
		public static LawOfficer GetLawOfficer(this IMediator mediator, int lawOfficerId)
		{
			return mediator.Send(new GetLawOfficerById.Request(lawOfficerId)).Result;
        }

        [NotNull]
        public static LawOfficer GetLawOfficer(this IMediator mediator, string lawOfficerId)
        {
            var (lawOfficer, _) = TryGetLawOfficerOrAlert(mediator, lawOfficerId);
            if (lawOfficer is null)
            {
                throw new ArgumentException($"{nameof(GetOffice)} received unchecked parameter '{lawOfficerId}'");
            }
            return lawOfficer;
        }

        [CanBeNull]
        private static LawOfficer TryGetLawOfficer(this IMediator mediator, int lawOfficerId)
		{
			return mediator.Send(new TryGetLawOfficerById.Request(lawOfficerId)).Result;
		}

        [NotNull]
        public static Tuple<LawOfficer, Alert> TryGetLawOfficerOrAlert(this IMediator mediator, string lawOfficerId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetLawOfficer, lawOfficerId);
        }

        [NotNull]
		public static LegalAssistant GetLegalAssistant(this IMediator mediator, int id)
		{
			return mediator.Send(new GetLegalAssistantById.Request(id)).Result;
        }

        [NotNull]
        public static LegalAssistant GetLegalAssistant(this IMediator mediator, string legalAssistantIdOrKey)
        {
            var (legalAssistant, _) = TryGetLegalAssistantOrAlert(mediator, legalAssistantIdOrKey);
            if (legalAssistant is null)
            {
                throw new ArgumentException($"{nameof(GetLegalAssistant)} received unchecked parameter '{legalAssistantIdOrKey}'");
            }
            return legalAssistant;
        }

        [CanBeNull]
        private static LegalAssistant TryGetLegalAssistant(this IMediator mediator, int id)
		{
			return mediator.Send(new TryGetLegalAssistantById.Request(id)).Result;
		}

		[CanBeNull]
		public static LegalAssistant TryGetLegalAssistant(this IMediator mediator, string key)
		{
			return mediator.Send(new TryGetLegalAssistantByKey.Request(key)).Result;
        }

        [CanBeNull]
        private static LegalAssistant TryGetLegalAssistant(this IMediator mediator, Identifier identifier)
        {
            if (identifier.HasId)
            {
                return TryGetLegalAssistant(mediator, identifier.Id);
            }

            return TryGetLegalAssistant(mediator, identifier.Key);
        }

        [NotNull]
        public static Tuple<LegalAssistant, Alert> TryGetLegalAssistantOrAlert(this IMediator mediator, string legalAssistantIdOrKey)
        {
            return TryGetObjectByIntIdOrKeyOrAlert(mediator, TryGetLegalAssistant, legalAssistantIdOrKey);
        }

        [NotNull]
		public static LegalDocument GetLegalDocument(this IMediator mediator, int legalDocumentId)
		{
			return mediator.Send(new GetLegalDocumentById.Request(legalDocumentId)).Result;
		}

		[NotNull]
		public static Newspaper GetNewspaper(this IMediator mediator, int newspaperId)
		{
			return mediator.Send(new GetNewspaperById.Request(newspaperId)).Result;
        }

        [NotNull]
        public static Newspaper GetNewspaper(this IMediator mediator, string newspaperId)
        {
            var (newspaper, _) = TryGetNewspaperOrAlert(mediator, newspaperId);
            if (newspaper is null)
            {
                throw new ArgumentException($"{nameof(GetNewspaper)} received unchecked parameter '{newspaperId}'");
            }
            return newspaper;
        }

        [CanBeNull]
        private static Newspaper TryGetNewspaper(this IMediator mediator, int newspaperId)
		{
			return mediator.Send(new TryGetNewspaperById.Request(newspaperId)).Result;
		}

        [NotNull]
        public static Tuple<Newspaper, Alert> TryGetNewspaperOrAlert(this IMediator mediator, string newspaperId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetNewspaper, newspaperId);
        }

        [NotNull]
		public static Tuple<IList<SimpleEFileTexasCode>, Notification> GetPartyTypes(this IMediator mediator, string courtCode, string caseTypeCode)
		{
			return mediator.Send(new GetPartyTypes.Request(courtCode, caseTypeCode)).Result;
		}

		[NotNull]
		public static Sale GetSale(this IMediator mediator, int saleId)
		{
			return mediator.Send(new GetSaleById.Request(saleId)).Result;
		}

		[NotNull]
		public static Setting GetSetting(this IMediator mediator, int settingId)
		{
			return mediator.Send(new GetSettingById.Request(settingId)).Result;
		}

		[NotNull]
		public static SettingCase GetSettingCase(this IMediator mediator, int settingCaseId)
		{
			return mediator.Send(new GetSettingCaseById.Request(settingCaseId)).Result;
		}

		[NotNull]
		public static StateCourt GetStateCourt(this IMediator mediator, int stateCourtId)
		{
			return mediator.Send(new GetStateCourtById.Request(stateCourtId)).Result;
        }

        [NotNull]
        public static StateCourt GetStateCourt(this IMediator mediator, string stateCourtId)
        {
            var (stateCourt, _) = TryGetStateCourtOrAlert(mediator, stateCourtId);
            if (stateCourt is null)
            {
                throw new ArgumentException($"{nameof(GetStateCourt)} received unchecked parameter '{stateCourtId}'");
            }
            return stateCourt;
        }

        [CanBeNull]
        private static StateCourt TryGetStateCourt(this IMediator mediator, int stateCourtId)
		{
			return mediator.Send(new TryGetStateCourtById.Request(stateCourtId)).Result;
		}

        [NotNull]
        public static Tuple<StateCourt, Alert> TryGetStateCourtOrAlert(this IMediator mediator, string stateCourtId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetStateCourt, stateCourtId);
        }

        [NotNull]
		public static IOrderedEnumerable<State> GetStatesForCountriesOrderedByDisplayOrderNumber(this IMediator mediator, params Country[] countries)
		{
			return mediator.Send(new GetStatesForCountriesOrderedByDisplayOrderNumber.Request(countries)).Result;
		}

		[NotNull]
		public static IOrderedEnumerable<State> GetStatesForCountryOrderedByDisplayOrderNumber(this IMediator mediator, Country country)
		{
			return mediator.Send(new GetStatesForCountryOrderedByDisplayOrderNumber.Request(country)).Result;
		}

		[NotNull]
		public static Subjurisdiction GetSubjurisdiction(this IMediator mediator, int subjurisdictionId)
		{
#if DEBUG
			if (EnvironmentExtensions.IsProgrammerBox())
			{
				var calledLookup = nameof(GetSubjurisdiction).TryGetBoolFromSessionStorage(false);
				if (calledLookup)
				{
					throw new Exception("It looks like you are calling _mediator." + nameof(GetSubjurisdiction) + " in a loop. instead use _mediator.GetSubjurisdictionCache() => then subjurisdictionCache.Get(x) inside the loop ");
				}

				ThreadExtensions.RemoveKey(nameof(GetSubjurisdiction));
				nameof(GetSubjurisdiction).TryGetBoolFromSessionStorage(true);
			}
#endif
			return mediator.GetSubjurisdictionCache().Get(subjurisdictionId);
		}
		[NotNull]
		public static Subjurisdiction GetSubjurisdiction(this IMediator mediator, string subjurisdictionKey)
		{
#if DEBUG
			if (EnvironmentExtensions.IsProgrammerBox())
			{
				var calledLookup = nameof(GetSubjurisdiction).TryGetBoolFromSessionStorage(false);
				if (calledLookup)
				{
					throw new Exception("It looks like you are calling _mediator." + nameof(GetSubjurisdiction) + " in a loop. instead use _mediator.GetSubjurisdictionCache() => then subjurisdictionCache.Get(x) inside the loop ");
				}

				ThreadExtensions.RemoveKey(nameof(GetSubjurisdiction));
				nameof(GetSubjurisdiction).TryGetBoolFromSessionStorage(true);
			}
#endif
			return mediator.GetSubjurisdictionCache().Get(subjurisdictionKey);
		}

        [CanBeNull]
        public static Subjurisdiction TryGetSubjurisdiction(this IMediator mediator, Identifier identifier)
        {
            if (identifier.HasId)
            {
                return TryGetSubjurisdiction(mediator, identifier.Id);
            }

            return TryGetSubjurisdiction(mediator, identifier.Key);
        }

        /// <summary>
        /// consider using SubjurisdictionCache if you are calling this function in a loop
        /// </summary>
        /// <param name="mediator"></param>
        /// <param name="subjurisdictionKey"></param>
        /// <returns></returns>
        [CanBeNull]
        public static Subjurisdiction TryGetSubjurisdiction(this IMediator mediator, string subjurisdictionKey)
        {
            return mediator.GetSubjurisdictionCache().TryGet(subjurisdictionKey);
        }

        [CanBeNull]
		public static Subjurisdiction TryGetSubjurisdiction(this IMediator mediator, int subjurisdictionId)
		{
            // commented out b/c is called by TryGetSubjurisdictionOrAlert which is used by FieldValidation which does call one by one
            // #if DEBUG
            // 			if (EnvironmentExtensions.IsProgrammerBox())
            // 			{
            // 				var calledLookup = nameof(GetSubjurisdiction).TryGetBoolFromSessionStorage(false);
            // 				if (calledLookup)
            // 				{
            // 					throw new Exception("It looks like you are calling _mediator." + nameof(TryGetSubjurisdiction) + " in a loop. instead use _mediator.GetSubjurisdictionCache() => then subjurisdictionCache.TryGet(x) inside the loop ");
            // 				}
            //
            // 				ThreadExtensions.RemoveKey(nameof(GetSubjurisdiction));
            // 				nameof(GetSubjurisdiction).TryGetBoolFromSessionStorage(true);
            // 			}
            // #endif
            return mediator.GetSubjurisdictionCache().TryGet(subjurisdictionId);
		}

        [NotNull]
        public static Tuple<Subjurisdiction, Alert> TryGetSubjurisdictionOrAlert(this IMediator mediator, string subjurisdictionIdOrKey)
        {
            return TryGetObjectByIntIdOrKeyOrAlert(mediator, TryGetSubjurisdiction, subjurisdictionIdOrKey);
        }

        [NotNull]
		public static IOrderedEnumerable<Subjurisdiction> GetSubjurisdictionsInJurisdictionOrderedByContractSortName(this IMediator mediator, [CanBeNull] string jurisdictionKey)
		{
			return mediator.Send(new GetSubjurisdictionsInJurisdictionOrderedByContractSortName.Request(jurisdictionKey)).Result;
		}

		[NotNull]
		public static Tract GetTract(this IMediator mediator, int tractId)
		{
			return mediator.Send(new GetSuitCaseTractById.Request(tractId)).Result;
		}

		[NotNull]
		public static TractPropertyAccount GetTractPropertyAccount(this IMediator mediator, int tractPropertyAccountId)
		{
			return mediator.Send(new GetSuitCaseTractPropertyAccountById.Request(tractPropertyAccountId)).Result;
		}

		[NotNull]
		public static TractTaxRecord GetTractTaxRecord(this IMediator mediator, int bankruptcyTaxRecordId)
		{
			return mediator.Send(new GetSuitCaseTractTaxRecordById.Request(bankruptcyTaxRecordId)).Result;
		}

		[NotNull]
		public static User GetUserAndResolveAlias(this IMediator mediator, int userId, bool resolveAlias = true)
		{
#if DEBUG
			if (EnvironmentExtensions.IsProgrammerBox())
			{
				var calledLookup = nameof(TryGetUserAndResolveAlias).TryGetBoolFromSessionStorage(false);
				if (calledLookup)
				{
					throw new Exception("It looks like you are calling _mediator." + nameof(TryGetUserAndResolveAlias) + " in a loop. instead use _mediator.CreateUserCache() => then userCache.Get(x) inside the loop ");
				}

				ThreadExtensions.RemoveKey(nameof(TryGetUserAndResolveAlias));
				nameof(TryGetUserAndResolveAlias).TryGetBoolFromSessionStorage(true);
			}
#endif

			return mediator.Send(new GetUserByIdResolveAlias.Request(userId, resolveAlias)).Result;
		}

		[CanBeNull]
		public static User TryGetUserAndResolveAlias(this IMediator mediator, int userId, bool resolveAlias = true)
		{
#if DEBUG
			if (EnvironmentExtensions.IsProgrammerBox())
			{
				var calledLookup = nameof(TryGetUserAndResolveAlias).TryGetBoolFromSessionStorage(false);
				if (calledLookup)
				{
					throw new Exception("It looks like you are calling _mediator." + nameof(TryGetUserAndResolveAlias) + " in a loop. instead use _mediator.CreateUserCache() => then userCache.Get(x) inside the loop ");
				}

				ThreadExtensions.RemoveKey(nameof(TryGetUserAndResolveAlias));
				nameof(TryGetUserAndResolveAlias).TryGetBoolFromSessionStorage(true);
			}
#endif

			return mediator.Send(new TryGetUserByIdResolveAlias.Request(userId, resolveAlias)).Result;
		}

		[CanBeNull]
        public static User TryGetUserAndResolveAlias(this IMediator mediator, string userKey, bool resolveAlias = true)
		{
#if DEBUG
			if (EnvironmentExtensions.IsProgrammerBox())
			{
				var calledLookup = nameof(TryGetUserAndResolveAlias).TryGetBoolFromSessionStorage(false);
				if (calledLookup)
				{
					throw new Exception("It looks like you are calling _mediator." + nameof(TryGetUserAndResolveAlias) + " in a loop. instead use _mediator.CreateUserCache() => then userCache.Get(x) inside the loop ");
				}

				ThreadExtensions.RemoveKey(nameof(TryGetUserAndResolveAlias));
				nameof(TryGetUserAndResolveAlias).TryGetBoolFromSessionStorage(true);
			}
#endif
			return mediator.Send(new TryGetUserByLoginNameResolveAlias.Request(userKey, resolveAlias)).Result;
		}

		[NotNull]
		public static UserCache CreateUserCache(this IMediator mediator, bool resolveAlias = true)
		{
			var userCache = new UserCache(mediator, resolveAlias:resolveAlias);
			return userCache;
		}

		[NotNull]
		public static IList<Hold> GetUserSelectableHoldsInDisplayOrder(this IMediator mediator)
		{
			return mediator.Send(new GetUserSelectableHoldsOrderedByPriority.Request()).Result;
		}

		[NotNull]
		public static WorkingSet GetWorkingSet(this IMediator mediator, int workingSetId)
		{
			return mediator.Send(new GetWorkingSetById.Request(workingSetId)).Result;
		}

		[NotNull]
		public static SchoolDistrict GetSchoolDistrict(this IMediator mediator, int schoolDistrictId)
		{
			return mediator.Send(new GetSchoolDistrictById.Request(schoolDistrictId)).Result;
        }

        [NotNull]
        public static SchoolDistrict GetSchoolDistrict(this IMediator mediator, string schoolDistrictId)
        {
            var (schoolDistrict, _) = TryGetSchoolDistrictOrAlert(mediator, schoolDistrictId);
            if (schoolDistrict is null)
            {
                throw new ArgumentException($"{nameof(GetSchoolDistrict)} received unchecked parameter '{schoolDistrictId}'");
            }
            return schoolDistrict;
        }

        [CanBeNull]
		public static SchoolDistrict TryGetSchoolDistrict(this IMediator mediator, int schoolDistrictId)
		{
			return mediator.Send(new TryGetSchoolDistrictById.Request(schoolDistrictId)).Result;
		}

        [NotNull]
        public static Tuple<SchoolDistrict, Alert> TryGetSchoolDistrictOrAlert(this IMediator mediator, string schoolDistrictId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetSchoolDistrict, schoolDistrictId);
        }

        [NotNull]
		public static IEnumerable<WorkingSet> GetWorkingSetsByReferenceId(this IMediator mediator, int referenceId)
		{
			return mediator.Send(new GetWorkingSetsByReferenceId.Request(referenceId)).Result;
		}

		[NotNull]
		public static IOrderedEnumerable<WorkingSet> GetWorkingSetsForUserOrderedByDisplayOrderNumber(this IMediator mediator, [CanBeNull] User user = null)
		{
			return mediator.Send(new GetWorkingSetsForUserOrderedByDisplayOrderNumber.Request(user)).Result;
		}

		[NotNull]
		public static IList<Alert> GetAsyncNotificationsForCurrentUser(this IMediator mediator, [NotNull] User user)
		{
			return mediator.Send(new GetAsyncNotificationsForUser.Request(user)).Result;
		}

		[NotNull]
		public static RavenWorkOrder GetWorkOrderByWorkOrderNumber(this IMediator mediator, string workOrderNumber)
		{
			return mediator.Send(new GetWorkOrderByWorkOrderNumber.Request(workOrderNumber)).Result;
		}

		[NotNull]
		public static IList<YearTotalClient> GetYearTotalsReportData(this IMediator mediator, YearTotalsReportRequest yearTotalsReportRequest, IEnumerable<EnterprisePropertyAccount> propertyAccounts = null)
		{
			return mediator.Send(new GetYearTotalsReportData.Request(yearTotalsReportRequest, propertyAccounts)).Result;
		}

		/// <summary>
		///     updates case tracking id, participant guids
		/// </summary>
		[NotNull]
		public static Tuple<EFileTexasCase, Notification> LookupCaseInEFileTexas(this IMediator mediator, Case @case)
		{
			return mediator.Send(new LookupCaseInEfileTexas.Request(@case)).Result;
		}

		[NotNull]
		public static Alert SaveToRavenDb(this IMediator mediator, RavenBankruptcyCase @case)
		{
			return mediator.Send(new SaveRavenBankruptcyCaseToRavenDb.Request(@case)).Result;
        }

        [NotNull]
        public static Alert SaveToRavenDb(this IMediator mediator, RavenBankruptcyCaseTract tract)
        {
            return mediator.Send(new SaveRavenBankruptcyCaseTractToRavenDb.Request(tract)).Result;
        }

        [NotNull]
        public static Alert SaveToRavenDb(this IMediator mediator, RavenSuitCaseTract tract)
        {
            return mediator.Send(new SaveRavenSuitCaseTractToRavenDb.Request(tract)).Result;
        }

        [NotNull]
		public static Alert SaveToRavenDb(this IMediator mediator, RavenSuitCase @case)
		{
			return mediator.Send(new SaveRavenSuitCaseToRavenDb.Request(@case)).Result;
		}

		[NotNull]
		public static Alert SaveToRavenDb(this IMediator mediator, RavenUser user)
		{
			return mediator.Send(new SaveRavenUserToRavenDb.Request(user)).Result;
		}

		[NotNull]
		public static Alert SaveToRavenDb(this IMediator mediator, RavenCounty county)
		{
			return mediator.Send(new SaveRavenCountyToRavenDb.Request(county)).Result;
		}

		[NotNull]
		public static Alert SaveToRavenDb(this IMediator mediator, RavenUserLastAction userLastAction)
		{
			return mediator.Send(new SaveRavenUserLastActionToRavenDb.Request(userLastAction)).Result;
		}

		[NotNull]
		public static Alert SaveToRavenDb(this IMediator mediator, Dataload dataload)
		{
			var result = mediator.Send(new SaveDataloadToRavenDb.Request(dataload)).Result;
			return result;
		}

		[NotNull]
		public static Alert SaveToRavenDb(this IMediator mediator, EnterprisePropertyAccount enterprisePropertyAccount)
		{
			return mediator.Send(new SaveEnterprisePropertyAccountToRavenDb.Request(enterprisePropertyAccount)).Result;
		}

		[NotNull]
		public static Alert SaveToRavenDb(this IMediator mediator, RavenForm form)
		{
			return mediator.Send(new SaveFormBankToRavenDb.Request(form)).Result;
		}
		[NotNull]
		public static Alert SaveToRavenDb(this IMediator mediator, RavenAsyncNotification form)
		{
#if DEBUG
            if (form.UserKey == "mvbadevl")
            {
                throw new ArgumentException(nameof(RavenAsyncNotification) + " must belong to a user, not mvbadevl");
            }
#endif
			return mediator.Send(new SaveAsyncNotificationToRavenDb.Request(form)).Result;
		}

		[NotNull]
		public static Alert SaveToRavenDb(this IMediator mediator, RavenUserImpersonationPermission permission)
		{
			return mediator.Send(new SaveRavenUserImpersonationPermissionToRavenDb.Request(permission)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Case @case)
		{
			return mediator.Send(new SaveSuitCaseToSqlServer.Request(@case)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, SaleEvent saleEvent)
		{
			return mediator.Send(new SaveSaleEventToSqlServer.Request(saleEvent)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, NonMvbaClientTract nonMvbaClientEvent)
		{
			return mediator.Send(new SaveSuitCaseNonMvbaClientTractToSqlServer.Request(nonMvbaClientEvent)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, SaleTract saleTract)
		{
			return mediator.Send(new SaveSaleTractToSqlServer.Request(saleTract)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, SchoolDistrict schoolDistrict)
		{
			return mediator.Send(new SaveSchoolDistrictToSqlServer.Request(schoolDistrict)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, SettingCase settingCase)
		{
			return mediator.Send(new SaveSettingCaseToSqlServer.Request(settingCase)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, BankruptcyClaim bankruptcyClaim)
		{
			return mediator.Send(new SaveBankruptcyCaseClaimToSqlServer.Request(bankruptcyClaim)).Result;
		}
		[NotNull]
		public static Alert DeleteFromSqlServer(this IMediator mediator, BankruptcyClaim bankruptcyClaim)
		{
			return mediator.Send(new DeleteBankruptcyCaseClaimFromSqlServer.Request(bankruptcyClaim)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, BankruptcyStatistic bankruptcyStatistic)
		{
			return mediator.Send(new SaveBankruptcyCaseStatisticToSqlServer.Request(bankruptcyStatistic)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, BankruptcyCourt bankruptcyCourt)
		{
			return mediator.Send(new SaveBankruptcyCourtToSqlServer.Request(bankruptcyCourt)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, BankruptcyPacerNameCorrection bankruptcyPacerNameCorrection)
		{
			return mediator.Send(new SaveBankruptcyPacerNameCorrectionToSqlServer.Request(bankruptcyPacerNameCorrection)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Citation citation)
		{
			return mediator.Send(new SaveSuitCaseDefendantCitationToSqlServer.Request(citation)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, USAttorney usAttorney)
		{
			return mediator.Send(new SaveUsAttorneyToSqlServer.Request(usAttorney)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, User user)
		{
			return mediator.Send(new SaveUserToSqlServer.Request(user)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Office office)
		{
			return mediator.Send(new SaveOfficeToSqlServer.Request(office)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Entity entity)
		{
			return mediator.Send(new SaveEntityToSqlServer.Request(entity)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, County county)
		{
			return mediator.Send(new SaveCountyToSqlServer.Request(county)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Clerk clerk)
		{
			return mediator.Send(new SaveClerkToSqlServer.Request(clerk)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, CommonCoPlaintiff commonCoPlaintiff)
		{
			return mediator.Send(new SaveCommonCoPlaintiffToSqlServer.Request(commonCoPlaintiff)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, CommonServiceParty commonServiceParty)
		{
			return mediator.Send(new SaveCommonServicePartyToSqlServer.Request(commonServiceParty)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, CommonBankruptcyTrustee commonBankruptcyTrustee)
		{
			return mediator.Send(new SaveCommonBankruptcyTrusteeToSqlServer.Request(commonBankruptcyTrustee)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, CommonBankruptcyAttorney commonBankruptcyAttorney)
		{
			return mediator.Send(new SaveCommonBankruptcyAttorneyToSqlServer.Request(commonBankruptcyAttorney)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, CommonDefendant commonDefendant)
		{
			return mediator.Send(new SaveCommonDefendantToSqlServer.Request(commonDefendant)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, CommonCoPlaintiffAmountType commonCoPlaintiffAmountType)
		{
			return mediator.Send(new SaveCommonCoPlaintiffAmountTypeToSqlServer.Request(commonCoPlaintiffAmountType)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, CoPlaintiffType coPlaintiffType)
		{
			return mediator.Send(new SaveCoPlaintiffTypeToSqlServer.Request(coPlaintiffType)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, AlternateBusinessName alternateBusinessName)
		{
			return mediator.Send(new SaveBankruptcyCaseAlternateBusinessNameToSqlServer.Request(alternateBusinessName)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, AlternateName alternateName)
		{
			return mediator.Send(new SaveBankruptcyCaseParticipantAlternateNameToSqlServer.Request(alternateName)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, EFileTexasSettings eFileTexasSettings)
		{
			return mediator.Send(new SaveEFileTexasSettingsToSqlServer.Request(eFileTexasSettings)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, EFileTexasLeadDocumentOptionalService eFileTexasLeadDocumentOptionalService)
		{
			return mediator.Send(new SaveSuitCaseEFileTexasLeadDocumentOptionalServiceToSqlServer.Request(eFileTexasLeadDocumentOptionalService)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, EFileTexasDocument eFileTexasDocument)
		{
			return mediator.Send(new SaveSuitCaseEFileTexasDocumentToSqlServer.Request(eFileTexasDocument)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, LawOfficer lawOfficer)
		{
			return mediator.Send(new SaveLawOfficerToSqlServer.Request(lawOfficer)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Newspaper newspaper)
		{
			return mediator.Send(new SaveNewspaperToSqlServer.Request(newspaper)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, LegalDocument legalDocument)
		{
			return mediator.Send(new SaveLegalDocumentToSqlServer.Request(legalDocument)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, StateCourt stateCourt)
		{
			return mediator.Send(new SaveStateCourtToSqlServer.Request(stateCourt)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, SettingEvent settingEvent)
		{
			return mediator.Send(new SaveSettingEventToSqlServer.Request(settingEvent)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Statistic statistic)
		{
			return mediator.Send(new SaveStatisticToSqlServer.Request(statistic)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, EFileTexasDocumentFiling eFileTexasDocumentFiling)
		{
			return mediator.Send(new SaveSuitCaseEFileTexasDocumentFilingToSqlServer.Request(eFileTexasDocumentFiling)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Answer answer)
		{
			return mediator.Send(new SaveSuitCaseDefendantCitationAnswerToSqlServer.Request(answer)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Hold hold)
		{
			return mediator.Send(new SaveHoldToSqlServer.Request(hold)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Jurisdiction jurisdiction)
		{
			return mediator.Send(new SaveJurisdictionToSqlServer.Request(jurisdiction)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Subjurisdiction subjurisdiction)
		{
			return mediator.Send(new SaveSubjurisdictionToSqlServer.Request(subjurisdiction)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, PenaltyAndInterestRate penaltyAndInterestRate)
		{
			return mediator.Send(new SavePenaltyAndInterestRateToSqlServer.Request(penaltyAndInterestRate)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, SubjurisdictionCollectionFee penaltyAndInterestRate)
		{
			return mediator.Send(new SaveSubjurisdictionCollectionFeeToSqlServer.Request(penaltyAndInterestRate)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Participant participant)
		{
			return mediator.Send(new SaveBankruptcyCaseParticipantToSqlServer.Request(participant)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Attorney attorney)
		{
			return mediator.Send(new SaveAttorneyToSqlServer.Request(attorney)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, LegalAssistant legalAssistant)
		{
			return mediator.Send(new SaveLegalAssistantToSqlServer.Request(legalAssistant)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Sale sale)
		{
			return mediator.Send(new SaveSaleToSqlServer.Request(sale)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Defendant defendant)
		{
			return mediator.Send(new SaveSuitCaseDefendantToSqlServer.Request(defendant)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, BankruptcyTract bankruptcyTract)
		{
			return mediator.Send(new SaveBankruptcyCaseTractToSqlServer.Request(bankruptcyTract)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, BankruptcyAttorney bankruptcyAttorney)
		{
			return mediator.Send(new SaveBankruptcyCaseAttorneyToSqlServer.Request(bankruptcyAttorney)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, BankruptcyTaxRecord bankruptcyTaxRecord)
		{
			return mediator.Send(new SaveBankruptcyCaseTaxRecordToSqlServer.Request(bankruptcyTaxRecord)).Result;
		}
		[NotNull]
		public static Alert DeleteFromSqlServer(this IMediator mediator, BankruptcyTaxRecord bankruptcyTaxRecord)
		{
			return mediator.Send(new DeleteBankruptcyCaseTaxRecordFromSqlServer.Request(bankruptcyTaxRecord)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, BankruptcyClaimTaxRecord bankruptcyClaimTaxRecord)
		{
			return mediator.Send(new SaveBankruptcyCaseClaimTaxRecordToSqlServer.Request(bankruptcyClaimTaxRecord)).Result;
		}
		[NotNull]
		public static Alert DeleteFromSqlServer(this IMediator mediator, BankruptcyClaimTaxRecord bankruptcyClaimTaxRecord)
		{
			return mediator.Send(new DeleteBankruptcyCaseClaimTaxRecordFromSqlServer.Request(bankruptcyClaimTaxRecord)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, TractTaxRecord tractTaxRecord)
		{
			return mediator.Send(new SaveSuitCaseTractTaxRecordToSqlServer.Request(tractTaxRecord)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, TractCoPlaintiff tractCoPlaintiff)
		{
			return mediator.Send(new SaveSuitCaseTractCoPlaintiffToSqlServer.Request(tractCoPlaintiff)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, TractCoPlaintiffAmount tractCoPlaintiffAmount)
		{
			return mediator.Send(new SaveSuitCaseTractCoPlaintiffAmountToSqlServer.Request(tractCoPlaintiffAmount)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, WorkingSet workingSet)
		{
			return mediator.Send(new SaveWorkingSetToSqlServer.Request(workingSet)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, CaseSet caseSet)
		{
			return mediator.Send(new SaveCaseSetToSqlServer.Request(caseSet)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Setting setting)
		{
			return mediator.Send(new SaveSettingToSqlServer.Request(setting)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Tract tract, bool saveToRavenDb=true)
		{
			return mediator.Send(new SaveSuitCaseTractToSqlServer.Request(tract, saveToRavenDb)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Claimant claimant)
		{
			return mediator.Send(new SaveBankruptcyCaseClaimantToSqlServer.Request(claimant)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, CoPlaintiffStatistic coPlaintiffStatistic)
		{
			return mediator.Send(new SaveCoPlaintiffStatisticToSqlServer.Request(coPlaintiffStatistic)).Result;
        }

        [NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, TractPropertyAccount tractPropertyAccount)
		{
			return mediator.Send(new SaveSuitCaseTractPropertyAccountToSqlServer.Request(tractPropertyAccount)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, BankruptcyPropertyAccount bankruptcyPropertyAccount)
		{
			return mediator.Send(new SaveBankruptcyCasePropertyAccountToSqlServer.Request(bankruptcyPropertyAccount)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope)
		{
			return mediator.Send(new SaveSuitCaseEFileTexasCaseFilingEnvelopeToSqlServer.Request(eFileTexasCaseFilingEnvelope)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, CaseFee caseFee)
		{
			return mediator.Send(new SaveSuitCaseCaseFeeToSqlServer.Request(caseFee)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, Party party)
		{
			return mediator.Send(new SaveSuitCasePartyToSqlServer.Request(party)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, CaseEvent caseEvent)
		{
			return mediator.Send(new SaveSuitCaseCaseEventToSqlServer.Request(caseEvent)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, BankruptcyCaseEvent caseEvent)
		{
			return mediator.Send(new SaveBankruptcyCaseEventToSqlServer.Request(caseEvent)).Result;
		}

		[NotNull]
		public static Alert SaveToSqlServer(this IMediator mediator, BankruptcyCase @case)
		{
			return mediator.Send(new SaveBankruptcyCaseToSqlServer.Request(@case)).Result;
		}
        
		[NotNull]
		public static Tuple<string, DataloadLogEntry[]> SendAsync<T>(this IMediator mediator, T request, DateTime? runAfter=null)
			where T : IRequest<Notification<ResultType>>, IHaveMessagePriority
		{
			return IoCUtility.GetInstance<IRavenDbMessageRepository>().Save(request, mediator.CurrentUser().LoginName, runAfter:runAfter);
		}

		[NotNull]
		public static ContactDetails ToContactDetails(this IMediator mediator, [CanBeNull] Address address)
		{
			if (address is AddressWithCountryAndCounty addressWithCountryAndCounty)
			{
				return mediator.Send(new ConvertToContactDetails.Request(addressWithCountryAndCounty)).Result;
			}

			if (address is AddressWithCountry addressWithCountry)
			{
				return mediator.Send(new ConvertToContactDetails.Request(addressWithCountry)).Result;
			}

			if (address is AddressWithCounty addressWithCounty)
			{
				return mediator.Send(new ConvertToContactDetails.Request(addressWithCounty)).Result;
			}

			return mediator.Send(new ConvertToContactDetails.Request(address)).Result;
		}

		[NotNull]
		public static ContactDetails ToContactDetails(this IMediator mediator, AddressWithCountry address)
		{
			if (address is AddressWithCountryAndCounty addressWithCountryAndCounty)
			{
				return mediator.Send(new ConvertToContactDetails.Request(addressWithCountryAndCounty)).Result;
			}

			return mediator.Send(new ConvertToContactDetails.Request(address)).Result;
		}
        
		[NotNull]
		public static RavenBankruptcyCase ToRavenBankruptcyCase(this IMediator mediator, BankruptcyCase bankruptcyCase)
		{
			return mediator.Send(new ConvertDomainBankruptcyCaseToRavenBankruptcyCase.Request(bankruptcyCase)).Result;
        }

        [NotNull]
        public static RavenBankruptcyCaseTract ToRavenBankruptcyTract(this IMediator mediator, BankruptcyTract bankruptcyTract)
        {
            return mediator.Send(new ConvertDomainBankruptcyTractToRavenBankruptcyCaseTract.Request(bankruptcyTract)).Result;
        }

        [NotNull]
        public static RavenSuitCaseTract ToRavenSuitCaseTract(this IMediator mediator, Tract tract)
        {
            return mediator.Send(new ConvertDomainTractToRavenSuitCaseTract.Request(tract)).Result;
        }

        [NotNull]
		public static RavenSuitCase ToRavenSuitCase(this IMediator mediator, Case @case,
			List<Party> parties = null, List<Tract> tracts = null, List<Defendant> defendants = null,
			List<EFileTexasCaseFilingEnvelope> eFileEnvelopes = null,
			List<Answer> answers = null)
		{
			return mediator.Send(new ConvertDomainCaseToRavenSuitCase.Request(@case, parties, tracts, defendants, eFileEnvelopes, answers)).Result;
		}

		[NotNull]
		public static RavenCounty ToRavenCounty(this IMediator mediator, County county)
		{
			return mediator.Send(new ConvertDomainCountyToRavenCounty.Request(county)).Result;
		}
		[NotNull]
		public static RavenUser ToRavenUser(this IMediator mediator, User user)
		{
			return mediator.Send(new ConvertDomainUserToRavenUser.Request(user)).Result;
		}

		[NotNull]
		public static SubjurisdictionModel ToSubjurisdictionModel(this IMediator mediator, Subjurisdiction subjurisdiction)
		{
			return mediator.Send(new ConvertSubjurisdictionToSubjurisdictionModel.Request(subjurisdiction)).Result;
        }

        [NotNull]
        public static Attorney GetAttorney(this IMediator mediator, string attorneyIdOrKey)
        {
            var (attorney, _) = TryGetAttorneyOrAlert(mediator, attorneyIdOrKey);
            if (attorney is null)
            {
                throw new ArgumentException($"{nameof(GetAttorney)} received unchecked parameter '{attorneyIdOrKey}'");
            }
            return attorney;
        }


        [CanBeNull]
        public static Attorney TryGetAttorney(this IMediator mediator, Identifier countyId)
        {
            if (countyId.HasId)
            {
                return TryGetAttorney(mediator, countyId.Id);
            }

            return TryGetAttorney(mediator, countyId.Key);
        }

        [CanBeNull]
		public static Attorney TryGetAttorney(this IMediator mediator, int attorneyId)
		{
			return mediator.Send(new TryGetAttorneyById.Request(attorneyId)).Result;
        }

        [NotNull]
        public static Tuple<Attorney, Alert> TryGetAttorneyOrAlert(this IMediator mediator, string attorneyIdOrKey)
        {
            return TryGetObjectByIntIdOrKeyOrAlert(mediator, TryGetAttorney, attorneyIdOrKey);
        }

        [NotNull]
        public static BankruptcyAttorney GetBankruptcyAttorney(this IMediator mediator, string bankruptcyAttorneyId)
        {
            var (bankruptcyAttorney, _) = TryGetBankruptcyAttorneyOrAlert(mediator, bankruptcyAttorneyId);
            if (bankruptcyAttorney is null)
            {
                throw new ArgumentException($"{nameof(GetBankruptcyAttorney)} received unchecked parameter '{bankruptcyAttorneyId}'");
            }
            return bankruptcyAttorney;
        }

        [CanBeNull]
		public static BankruptcyAttorney TryGetBankruptcyAttorney(this IMediator mediator, int bankruptcyAttorneyId)
		{
			return mediator.Send(new TryGetBankruptcyAttorneyById.Request(bankruptcyAttorneyId)).Result;
		}

        [NotNull]
        public static Tuple<BankruptcyAttorney, Alert> TryGetBankruptcyAttorneyOrAlert(this IMediator mediator, string bankruptcyAttorneyId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetBankruptcyAttorney, bankruptcyAttorneyId);
        }

        [CanBeNull]
        public static BankruptcyCase TryGetBankruptcyCase(this IMediator mediator, int bankruptcyCaseId)
        {
            return mediator.Send(new TryGetBankruptcyCaseById.Request(bankruptcyCaseId)).Result;
        }

        [NotNull]
        public static BankruptcyCase GetBankruptcyCase(this IMediator mediator, string bankruptcyCaseIdOrCaseNumber)
        {
            var (bankruptcy, _) = TryGetBankruptcyCaseOrAlert(mediator, bankruptcyCaseIdOrCaseNumber);
            if (bankruptcy is null)
            {
                // case exists in ravendb but not in sql server, try to remove it from ravendb
                if (int.TryParse(bankruptcyCaseIdOrCaseNumber, out var intId))
                {
                    mediator.Send(new DeleteBankruptcyCaseFromRavenDb.Request(intId)).Wait();
                }
                else
                {
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    using (var session = ravenDbRepository.OpenSessionForQuery)
                    {
                        var query = session.Query<BankruptcyCaseSearchIndex.BankruptcyCaseSearchFields, BankruptcyCaseSearchIndex>()
                            .Where(x => x.CaseNumber == bankruptcyCaseIdOrCaseNumber);
                        var matches = session.GetAllFrom(query).ToList();
                        if (matches.Count == 1)
                        {
                            mediator.Send(new DeleteBankruptcyCaseFromRavenDb.Request(matches[0].BankruptcyCaseId)).Wait();
                        }
                    }
                }

                throw new ArgumentException($"{nameof(GetBankruptcyCase)} received unchecked parameter '{bankruptcyCaseIdOrCaseNumber}'");
            }
            return bankruptcy;
        }

        [NotNull]
        public static Tuple<BankruptcyCase,Alert> TryGetBankruptcyCaseOrAlert(this IMediator mediator, string bankruptcyCaseId)
		{
            return TryGetObjectByIntIdOrAlert(mediator, TryGetBankruptcyCase, bankruptcyCaseId);
        }

        [NotNull]
        public static BankruptcyCaseEvent GetBankruptcyCaseEvent(this IMediator mediator, string bankruptcyCaseEventId)
        {
            var (bce, _) = TryGetBankruptcyCaseEventOrAlert(mediator, bankruptcyCaseEventId);
            if (bce is null)
            {
                throw new ArgumentException($"{nameof(GetBankruptcyCaseEvent)} received unchecked parameter '{bankruptcyCaseEventId}'");
            }
            return bce;
        }

        [CanBeNull]
		public static BankruptcyCaseEvent TryGetBankruptcyCaseEvent(this IMediator mediator, int bankruptcyCaseEventId)
		{
			return mediator.Send(new TryGetBankruptcyCaseEventById.Request(bankruptcyCaseEventId)).Result;
		}

        [NotNull]
        public static Tuple<BankruptcyCaseEvent, Alert> TryGetBankruptcyCaseEventOrAlert(this IMediator mediator, string bankruptcyCaseEventId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetBankruptcyCaseEvent, bankruptcyCaseEventId);
        }

        [NotNull]
        public static BankruptcyCourt GetBankruptcyCourt(this IMediator mediator, string bankruptcyCourtId)
        {
            var (bankruptcyCourt, _) = TryGetBankruptcyCourtOrAlert(mediator, bankruptcyCourtId);
            if (bankruptcyCourt is null)
            {
                throw new ArgumentException($"{nameof(GetBankruptcyCourt)} received unchecked parameter '{bankruptcyCourtId}'");
            }
            return bankruptcyCourt;
        }

        [CanBeNull]
		public static BankruptcyCourt TryGetBankruptcyCourt(this IMediator mediator, int bankruptcyCourtId)
		{
			return mediator.Send(new TryGetBankruptcyCourtById.Request(bankruptcyCourtId)).Result;
		}

        [NotNull]
        public static Tuple<BankruptcyCourt, Alert> TryGetBankruptcyCourtOrAlert(this IMediator mediator, string bankruptcyCourtId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetBankruptcyCourt, bankruptcyCourtId);
        }

        [NotNull]
        public static BankruptcyPropertyAccount GetBankruptcyPropertyAccount(this IMediator mediator, string bankruptcyPropertyAccountId)
        {
            var (bpa, _) = TryGetBankruptcyPropertyAccountOrAlert(mediator, bankruptcyPropertyAccountId);
            if (bpa is null)
            {
                throw new ArgumentException($"{nameof(GetBankruptcyPropertyAccount)} received unchecked parameter '{bankruptcyPropertyAccountId}'");
            }
            return bpa;
        }

        [CanBeNull]
        public static BankruptcyPropertyAccount TryGetBankruptcyPropertyAccount(this IMediator mediator, int bankruptcyPropertyAccountId)
		{
			return mediator.Send(new TryGetBankruptcyCaseTractPropertyAccountById.Request(bankruptcyPropertyAccountId)).Result;
		}

        [NotNull]
        public static Tuple<BankruptcyPropertyAccount, Alert> TryGetBankruptcyPropertyAccountOrAlert(this IMediator mediator, string bankruptcyPropertyAccountId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetBankruptcyPropertyAccount, bankruptcyPropertyAccountId);
        }

        [NotNull]
        public static BankruptcyTaxRecord GetBankruptcyTaxRecord(this IMediator mediator, string bankruptcyTaxRecordId)
        {
            var (bankruptcyTaxRecord, _) = TryGetBankruptcyTaxRecordOrAlert(mediator, bankruptcyTaxRecordId);
            if (bankruptcyTaxRecord is null)
            {
                throw new ArgumentException($"{nameof(GetBankruptcyTaxRecord)} received unchecked parameter '{bankruptcyTaxRecordId}'");
            }
            return bankruptcyTaxRecord;
        }

        [CanBeNull]
        private static BankruptcyTaxRecord TryGetBankruptcyTaxRecord(this IMediator mediator, int bankruptcyTaxRecordId)
		{
			return mediator.Send(new TryGetBankruptcyCaseTractPropertyAccountTaxRecordById.Request(bankruptcyTaxRecordId)).Result;
		}

        [NotNull]
        public static Tuple<BankruptcyTaxRecord, Alert> TryGetBankruptcyTaxRecordOrAlert(this IMediator mediator, string bankruptcyTaxRecordId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetBankruptcyTaxRecord, bankruptcyTaxRecordId);
        }

        [NotNull]
        public static BankruptcyTract GetBankruptcyTract(this IMediator mediator, string bankruptcyTractId)
        {
            var (bankruptcyTract, _) = TryGetBankruptcyTractOrAlert(mediator, bankruptcyTractId);
            if (bankruptcyTract is null)
            {
                throw new ArgumentException($"{nameof(GetBankruptcyTract)} received unchecked parameter '{bankruptcyTractId}'");
            }
            return bankruptcyTract;
        }

        [CanBeNull]
		public static BankruptcyTract TryGetBankruptcyTract(this IMediator mediator, int bankruptcyTractId)
		{
			return mediator.Send(new TryGetBankruptcyCaseTractById.Request(bankruptcyTractId)).Result;
		}
        
        [NotNull]
        public static Tuple<BankruptcyTract, Alert> TryGetBankruptcyTractOrAlert(this IMediator mediator, string bankruptcyTractId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetBankruptcyTract, bankruptcyTractId);
        }

        [NotNull]
        public static CaseEvent GetCaseEvent(this IMediator mediator, string caseEventId)
        {
            var (caseEvent, _) = TryGetCaseEventOrAlert(mediator, caseEventId);
            if (caseEvent is null)
            {
                throw new ArgumentException($"{nameof(GetCaseEvent)} received unchecked parameter '{caseEventId}'");
            }
            return caseEvent;
        }

        [CanBeNull]
		public static CaseEvent TryGetCaseEvent(this IMediator mediator, int caseEventId)
		{
			return mediator.Send(new TryGetSuitCaseCaseEventById.Request(caseEventId)).Result;
		}

        [NotNull]
        public static Tuple<CaseEvent, Alert> TryGetCaseEventOrAlert(this IMediator mediator, string caseEventId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetCaseEvent, caseEventId);
        }

        [NotNull]
        public static Citation GetCitation(this IMediator mediator, string citationId)
        {
            var (citation, _) = TryGetCitationOrAlert(mediator, citationId);
            if (citation is null)
            {
                throw new ArgumentException($"{nameof(GetCitation)} received unchecked parameter '{citationId}'");
            }
            return citation;
        }

        [CanBeNull]
		public static Citation TryGetCitation(this IMediator mediator, int citationId)
		{
			return mediator.Send(new TryGetSuitCaseDefendantCitationById.Request(citationId)).Result;
		}

        [NotNull]
        public static Tuple<Citation, Alert> TryGetCitationOrAlert(this IMediator mediator, string citationId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetCitation, citationId);
        }

        [NotNull]
        public static Claimant GetClaimant(this IMediator mediator, string claimantId)
        {
            var (claimant, _) = TryGetClaimantOrAlert(mediator, claimantId);
            if (claimant is null)
            {
                throw new ArgumentException($"{nameof(GetClaimant)} received unchecked parameter '{claimantId}'");
            }
            return claimant;
        }

        [CanBeNull]
		public static Claimant TryGetClaimant(this IMediator mediator, int claimantId)
		{
			return mediator.Send(new TryGetBankruptcyCaseClaimantById.Request(claimantId)).Result;
		}

        [NotNull]
        public static Tuple<Claimant, Alert> TryGetClaimantOrAlert(this IMediator mediator, string claimantId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetClaimant, claimantId);
        }

        [NotNull]
        public static BankruptcyClaim GetClaim(this IMediator mediator, string claimId)
        {
            var (claim, _) = TryGetClaimOrAlert(mediator, claimId);
            if (claim is null)
            {
                throw new ArgumentException($"{nameof(GetClaim)} received unchecked parameter '{claimId}'");
            }
            return claim;
        }

        [CanBeNull]
		public static BankruptcyClaim TryGetClaim(this IMediator mediator, int claimId)
		{
			return mediator.Send(new TryGetBankruptcyCaseClaimById.Request(claimId)).Result;
		}

        [NotNull]
        public static Tuple<BankruptcyClaim, Alert> TryGetClaimOrAlert(this IMediator mediator, string claimId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetClaim, claimId);
        }

        [NotNull]
        public static CommonCoPlaintiff GetCommonCoPlaintiff(this IMediator mediator, string commonCoPlaintiffId)
        {
            var (commonCoPlaintiff, _) = TryGetCommonCoPlaintiffOrAlert(mediator, commonCoPlaintiffId);
            if (commonCoPlaintiff is null)
            {
                throw new ArgumentException($"{nameof(GetCommonCoPlaintiff)} received unchecked parameter '{commonCoPlaintiffId}'");
            }
            return commonCoPlaintiff;
        }

        [CanBeNull]
		public static CommonCoPlaintiff TryGetCommonCoPlaintiff(this IMediator mediator, int commonCoPlaintiffId)
		{
			return mediator.Send(new TryGetCommonCoPlaintiffById.Request(commonCoPlaintiffId)).Result;
		}

        [NotNull]
        public static Tuple<CommonCoPlaintiff, Alert> TryGetCommonCoPlaintiffOrAlert(this IMediator mediator, string commonCoPlaintiffId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetCommonCoPlaintiff, commonCoPlaintiffId);
        }

        [CanBeNull]
		public static CommonCoPlaintiffAmountType TryGetCommonCoPlaintiffAmountType(this IMediator mediator, int commonCoPlaintiffId)
		{
			return mediator.Send(new TryGetCommonCoPlaintiffAmountTypeById.Request(commonCoPlaintiffId)).Result;
		}
		[NotNull]
		public static CommonCoPlaintiffAmountType GetCommonCoPlaintiffAmountType(this IMediator mediator, int commonCoPlaintiffId)
		{
			return mediator.Send(new GetCommonCoPlaintiffAmountTypeById.Request(commonCoPlaintiffId)).Result;
        }
        
        [NotNull]
        public static CommonCoPlaintiffAmountType GetCommonCoPlaintiffAmountType(this IMediator mediator, string commonCoPlaintiffId)
        {
            var (commonCoPlaintiffAmountType, _) = TryGetCommonCoPlaintiffAmountTypeOrAlert(mediator, commonCoPlaintiffId);
            if (commonCoPlaintiffAmountType is null)
            {
                throw new ArgumentException($"{nameof(GetCommonCoPlaintiffAmountType)} received unchecked parameter '{commonCoPlaintiffId}'");
            }
            return commonCoPlaintiffAmountType;
        }

        [NotNull]
        public static Tuple<CommonCoPlaintiffAmountType, Alert> TryGetCommonCoPlaintiffAmountTypeOrAlert(this IMediator mediator, string commonCoPlaintiffId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetCommonCoPlaintiffAmountType, commonCoPlaintiffId);
        }

        [NotNull]
        public static CommonServiceParty GetCommonServiceParty(this IMediator mediator, string commonServicePartyId)
        {
            var (commonServiceParty, _) = TryGetCommonServicePartyOrAlert(mediator, commonServicePartyId);
            if (commonServiceParty is null)
            {
                throw new ArgumentException($"{nameof(GetOffice)} received unchecked parameter '{commonServicePartyId}'");
            }
            return commonServiceParty;
        }

        [CanBeNull]
		public static CommonServiceParty TryGetCommonServiceParty(this IMediator mediator, int commonServicePartyId)
		{
			return mediator.Send(new TryGetCommonServicePartyById.Request(commonServicePartyId)).Result;
		}

        [NotNull]
        public static Tuple<CommonServiceParty, Alert> TryGetCommonServicePartyOrAlert(this IMediator mediator, string commonServicePartyId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetCommonServiceParty, commonServicePartyId);
        }

        [NotNull]
        public static CoPlaintiffType GetCoPlaintiffType(this IMediator mediator, string coPlaintiffTypeId)
        {
            var (coPlaintiffType, _) = TryGetCoPlaintiffTypeOrAlert(mediator, coPlaintiffTypeId);
            if (coPlaintiffType is null)
            {
                throw new ArgumentException($"{nameof(GetCoPlaintiffType)} received unchecked parameter '{coPlaintiffTypeId}'");
            }
            return coPlaintiffType;
        }

        [CanBeNull]
		public static CoPlaintiffType TryGetCoPlaintiffType(this IMediator mediator, int coPlaintiffTypeId)
		{
			return mediator.Send(new TryGetCoPlaintiffTypeById.Request(coPlaintiffTypeId)).Result;
        }

        [NotNull]
        public static Tuple<CoPlaintiffType, Alert> TryGetCoPlaintiffTypeOrAlert(this IMediator mediator, string coPlaintiffTypeId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetCoPlaintiffType, coPlaintiffTypeId);
        }

        [NotNull]
        public static County GetCounty(this IMediator mediator, int countyId)
        {
            return mediator.Send(new GetCountyById.Request(countyId)).Result;
        }

        [NotNull]
        public static County GetCounty(this IMediator mediator, string countyIdOrKey)
        {
            var (county, _) = TryGetCountyOrAlert(mediator, countyIdOrKey);
            if (county is null)
            {
                throw new ArgumentException($"{nameof(GetCounty)} received unchecked parameter '{countyIdOrKey}'");
            }
            return county;
        }

        [CanBeNull]
        public static County TryGetCounty(this IMediator mediator, Identifier countyId)
        {
            if (countyId.HasId)
            {
                return TryGetCounty(mediator, countyId.Id);
            }

            return TryGetCounty(mediator, countyId.Key);
        }

        [CanBeNull]
        public static County TryGetCounty(this IMediator mediator, int countyId)
        {
            return mediator.Send(new TryGetCountyById.Request(countyId)).Result;
        }

        [NotNull]
        public static Tuple<County, Alert> TryGetCountyOrAlert(this IMediator mediator, string countyIdOrKey)
        {
            return TryGetObjectByIntIdOrKeyOrAlert(mediator, TryGetCounty, countyIdOrKey);
        }

        [CanBeNull]
        public static County TryGetCounty(this IMediator mediator, string key)
        {
            return mediator.Send(new TryGetCountyByKey.Request(key)).Result;
        }

        [NotNull]
        public static Defendant GetDefendant(this IMediator mediator, string defendantId)
        {
            var (defendant, _) = TryGetDefendantOrAlert(mediator, defendantId);
            if (defendant is null)
            {
                throw new ArgumentException($"{nameof(GetDefendant)} received unchecked parameter '{defendantId}'");
            }
            return defendant;
        }

        [CanBeNull]
		public static Defendant TryGetDefendant(this IMediator mediator, int defendantId)
		{
			return mediator.Send(new TryGetSuitCaseDefendantById.Request(defendantId)).Result;
		}

        [NotNull]
        public static Tuple<Defendant, Alert> TryGetDefendantOrAlert(this IMediator mediator, string defendantId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetDefendant, defendantId);
        }

        [CanBeNull]
		public static EFileTexasDocument TryGetEFileTexasDocument(this IMediator mediator, int id)
		{
			return mediator.Send(new TryGetEFileTexasDocumentById.Request(id)).Result;
        }

        [NotNull]
        public static Entity GetEntity(this IMediator mediator, string entityId)
        {
            var (entity, _) = TryGetEntityOrAlert(mediator, entityId);
            if (entity is null)
            {
                throw new ArgumentException($"{nameof(GetEntity)} received unchecked parameter '{entityId}'");
            }
            return entity;
        }

        [CanBeNull]
        private static Entity TryGetEntity(this IMediator mediator, int entityId)
		{
			return mediator.Send(new TryGetEntityById.Request(entityId)).Result;
		}

        [NotNull]
        public static Tuple<Entity, Alert> TryGetEntityOrAlert(this IMediator mediator, string entityId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetEntity, entityId);
        }

        [CanBeNull]
		public static Entity TryGetEntity(this IMediator mediator, string entityKey)
		{
			return mediator.Send(new TryGetEntityByKey.Request(entityKey)).Result;
		}

        [NotNull]
        public static Hold GetHold(this IMediator mediator, string holdIdOrKey)
        {
            var (hold, _) = TryGetHoldOrAlert(mediator, holdIdOrKey);
            if (hold is null)
            {
                throw new ArgumentException($"{nameof(GetHold)} received unchecked parameter '{holdIdOrKey}'");
            }
            return hold;
        }

        [CanBeNull]
        private static Hold TryGetHold(this IMediator mediator, int id)
		{
			return mediator.Send(new TryGetHoldById.Request(id)).Result;
		}

		[CanBeNull]
		public static Hold TryGetHold(this IMediator mediator, string key)
		{
			return mediator.GetHoldCache().TryGet(key);
        }

		[CanBeNull]
        private static Hold TryGetHold(this IMediator mediator, Identifier identifier)
		{
            if (identifier.HasId)
            {
                return TryGetHold(mediator, identifier.Id);
            }

            return TryGetHold(mediator, identifier.Key);
        }

        [NotNull]
        public static Tuple<Hold, Alert> TryGetHoldOrAlert(this IMediator mediator, string holdIdOrKey)
        {
            return TryGetObjectByIntIdOrKeyOrAlert(mediator, TryGetHold, holdIdOrKey);
        }

        [NotNull]
        public static LegalDocument GetLegalDocument(this IMediator mediator, string legalDocumentId)
        {
            var (legalDocument, _) = TryGetLegalDocumentOrAlert(mediator, legalDocumentId);
            if (legalDocument is null)
            {
                throw new ArgumentException($"{nameof(GetLegalDocument)} received unchecked parameter '{legalDocumentId}'");
            }
            return legalDocument;
        }

        [CanBeNull]
		public static LegalDocument TryGetLegalDocument(this IMediator mediator, int legalDocumentId)
		{
			return mediator.Send(new TryGetLegalDocumentById.Request(legalDocumentId)).Result;
		}

        [NotNull]
        public static Tuple<LegalDocument, Alert> TryGetLegalDocumentOrAlert(this IMediator mediator, string legalDocumentId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetLegalDocument, legalDocumentId);
        }

        [NotNull]
        public static Office GetOffice(this IMediator mediator, string officeIdOrKey)
        {
            var (office, _) = TryGetOfficeOrAlert(mediator, officeIdOrKey);
            if (office is null)
            {
                throw new ArgumentException($"{nameof(GetOffice)} received unchecked parameter '{officeIdOrKey}'");
            }
            return office;
        }

        [CanBeNull]
        private static Office TryGetOffice(this IMediator mediator, int officeId)
		{
			return mediator.Send(new TryGetOfficeById.Request(officeId)).Result;
		}
        
        [CanBeNull]
        public static Office TryGetOffice(this IMediator mediator, string key)
        {
            return mediator.Send(new TryGetOfficeByKey.Request(key)).Result;
        }
        
        [CanBeNull]
        private static Office TryGetOffice(this IMediator mediator, Identifier identifier)
        {
            if (identifier.HasId)
            {
                return TryGetOffice(mediator, identifier.Id);
            }
            return TryGetOffice(mediator, identifier.Key);
        }

        [NotNull]
        public static Tuple<Office, Alert> TryGetOfficeOrAlert(this IMediator mediator, string officeIdOrKey)
        {
            return TryGetObjectByIntIdOrKeyOrAlert(mediator, TryGetOffice, officeIdOrKey);
        }

        [NotNull]
        public static Participant GetParticipant(this IMediator mediator, string participantId)
        {
            var (participant, _) = TryGetParticipantOrAlert(mediator, participantId);
            if (participant is null)
            {
                throw new ArgumentException($"{nameof(GetParticipant)} received unchecked parameter '{participantId}'");
            }
            return participant;
        }

        [CanBeNull]
        private static Participant TryGetParticipant(this IMediator mediator, int participantId)
		{
			return mediator.Send(new TryGetBankruptcyCaseParticipantById.Request(participantId)).Result;
		}

        [NotNull]
        public static Tuple<Participant, Alert> TryGetParticipantOrAlert(this IMediator mediator, string participantId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetParticipant, participantId);
        }
        
        [NotNull]
        public static Party GetParty(this IMediator mediator, int partyId)
		{
			return mediator.Send(new GetSuitCasePartyById.Request(partyId)).Result;
        }

        [NotNull]
        public static Party GetParty(this IMediator mediator, string partyId)
        {
            var (party, _) = TryGetPartyOrAlert(mediator, partyId);
            if (party is null)
            {
                throw new ArgumentException($"{nameof(GetParty)} received unchecked parameter '{partyId}'");
            }
            return party;
        }

        [CanBeNull]
        private static Party TryGetParty(this IMediator mediator, int partyId)
		{
			return mediator.Send(new TryGetSuitCasePartyById.Request(partyId)).Result;
		}

        [NotNull]
        public static Tuple<Party, Alert> TryGetPartyOrAlert(this IMediator mediator, string partyId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetParty, partyId);
        }

        [NotNull]
        public static PenaltyAndInterestRate GetPenaltyAndInterestRate(this IMediator mediator, string penaltyAndInterestRateId)
        {
            var (penaltyAndInterestRate, _) = TryGetPenaltyAndInterestRateOrAlert(mediator, penaltyAndInterestRateId);
            if (penaltyAndInterestRate is null)
            {
                throw new ArgumentException($"{nameof(GetPenaltyAndInterestRate)} received unchecked parameter '{penaltyAndInterestRateId}'");
            }
            return penaltyAndInterestRate;
        }

        [CanBeNull]
        private static PenaltyAndInterestRate TryGetPenaltyAndInterestRate(this IMediator mediator, int penaltyAndInterestRateId)
		{
			return mediator.Send(new TryGetPenaltyAndInterestRateById.Request(penaltyAndInterestRateId)).Result;
		}

        [NotNull]
        public static Tuple<PenaltyAndInterestRate, Alert> TryGetPenaltyAndInterestRateOrAlert(this IMediator mediator, string penaltyAndInterestRateId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetPenaltyAndInterestRate, penaltyAndInterestRateId);
        }

        [NotNull]
        public static Sale GetSale(this IMediator mediator, string saleId)
        {
            var (sale, _) = TryGetSaleOrAlert(mediator, saleId);
            if (sale is null)
            {
                throw new ArgumentException($"{nameof(GetSale)} received unchecked parameter '{saleId}'");
            }
            return sale;
        }

        [CanBeNull]
		public static Sale TryGetSale(this IMediator mediator, int saleId)
		{
			return mediator.Send(new TryGetSaleById.Request(saleId)).Result;
		}

        [NotNull]
        public static Tuple<Sale, Alert> TryGetSaleOrAlert(this IMediator mediator, string saleId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetSale, saleId);
        }

        [NotNull]
        public static SaleEvent GetSaleEvent(this IMediator mediator, string saleEventId)
        {
            var (saleEvent, _) = TryGetSaleEventOrAlert(mediator, saleEventId);
            if (saleEvent is null)
            {
                throw new ArgumentException($"{nameof(GetSaleEvent)} received unchecked parameter '{saleEventId}'");
            }
            return saleEvent;
        }

        [CanBeNull]
		public static SaleEvent TryGetSaleEvent(this IMediator mediator, int saleEventId)
		{
			return mediator.Send(new TryGetSaleEventById.Request(saleEventId)).Result;
		}

        [NotNull]
        public static Tuple<SaleEvent, Alert> TryGetSaleEventOrAlert(this IMediator mediator, string saleEventId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetSaleEvent, saleEventId);
        }

        [NotNull]
        public static SaleTract GetSaleTract(this IMediator mediator, string saleTractId)
        {
            var (saleTract, _) = TryGetSaleTractOrAlert(mediator, saleTractId);
            if (saleTract is null)
            {
                throw new ArgumentException($"{nameof(GetSaleTract)} received unchecked parameter '{saleTractId}'");
            }
            return saleTract;
        }

        [CanBeNull]
		public static SaleTract TryGetSaleTract(this IMediator mediator, int saleTractId)
		{
			return mediator.Send(new TryGetSaleTractById.Request(saleTractId)).Result;
		}

        [NotNull]
        public static Tuple<SaleTract, Alert> TryGetSaleTractOrAlert(this IMediator mediator, string saleTractId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetSaleTract, saleTractId);
        }

        [NotNull]
        public static Setting GetSetting(this IMediator mediator, string settingId)
        {
            var (setting, _) = TryGetSettingOrAlert(mediator, settingId);
            if (setting is null)
            {
                throw new ArgumentException($"{nameof(GetSetting)} received unchecked parameter '{settingId}'");
            }
            return setting;
        }

        [CanBeNull]
		public static Setting TryGetSetting(this IMediator mediator, int settingId)
		{
			return mediator.Send(new TryGetSettingById.Request(settingId)).Result;
		}

        [NotNull]
        public static Tuple<Setting, Alert> TryGetSettingOrAlert(this IMediator mediator, string settingId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetSetting, settingId);
        }
        
        [NotNull]
        public static SettingCase GetSettingCase(this IMediator mediator, string settingCaseId)
        {
            var (settingCase, _) = TryGetSettingCaseOrAlert(mediator, settingCaseId);
            if (settingCase is null)
            {
                throw new ArgumentException($"{nameof(GetSettingCase)} received unchecked parameter '{settingCaseId}'");
            }
            return settingCase;
        }

        [CanBeNull]
		public static SettingCase TryGetSettingCase(this IMediator mediator, int settingCaseId)
		{
			return mediator.Send(new TryGetSettingCaseById.Request(settingCaseId)).Result;
		}

        [NotNull]
        public static Tuple<SettingCase, Alert> TryGetSettingCaseOrAlert(this IMediator mediator, string settingCaseId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetSettingCase, settingCaseId);
        }

        [NotNull]
        public static SettingEvent GetSettingEvent(this IMediator mediator, string settingEventId)
        {
            var (settingEvent, _) = TryGetSettingEventOrAlert(mediator, settingEventId);
            if (settingEvent is null)
            {
                throw new ArgumentException($"{nameof(GetSettingEvent)} received unchecked parameter '{settingEventId}'");
            }
            return settingEvent;
        }

        [CanBeNull]
		public static SettingEvent TryGetSettingEvent(this IMediator mediator, int settingEventId)
		{
			return mediator.Send(new TryGetSettingEventById.Request(settingEventId)).Result;
		}

        [NotNull]
        public static Tuple<SettingEvent, Alert> TryGetSettingEventOrAlert(this IMediator mediator, string settingEventId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetSettingEvent, settingEventId);
        }
        
        [NotNull]
        public static SubjurisdictionCollectionFee GetSubjurisdictionCollectionFee(this IMediator mediator, string collectionFeeId)
        {
            var (subjurisdictionCollectionFee, _) = TryGetSubjurisdictionCollectionFeeOrAlert(mediator, collectionFeeId);
            if (subjurisdictionCollectionFee is null)
            {
                throw new ArgumentException($"{nameof(GetSubjurisdictionCollectionFee)} received unchecked parameter '{collectionFeeId}'");
            }
            return subjurisdictionCollectionFee;
        }

        [CanBeNull]
		public static SubjurisdictionCollectionFee TryGetSubjurisdictionCollectionFee(this IMediator mediator, int collectionFeeId)
		{
			return mediator.Send(new TryGetSubjurisdictionCollectionFeeById.Request(collectionFeeId)).Result;
		}

        [NotNull]
        public static Tuple<SubjurisdictionCollectionFee, Alert> TryGetSubjurisdictionCollectionFeeOrAlert(this IMediator mediator, string collectionFeeId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetSubjurisdictionCollectionFee, collectionFeeId);
        }

        [CanBeNull]
		public static SuitProcessingInstruction TryGetSuitProcessingInstruction(this IMediator mediator, string key)
		{
			return mediator.Send(new TryGetSuitProcessingInstructionByKey.Request(key)).Result;
		}

        [NotNull]
        public static Tract GetTract(this IMediator mediator, string tractId)
        {
            var (tract, _) = TryGetTractOrAlert(mediator, tractId);
            if (tract is null)
            {
                throw new ArgumentException($"{nameof(GetTract)} received unchecked parameter '{tractId}'");
            }
            return tract;
        }

        [CanBeNull]
		public static Tract TryGetTract(this IMediator mediator, int tractId)
		{
			return mediator.Send(new TryGetSuitCaseTractById.Request(tractId)).Result;
        }
        
        [NotNull]
        public static Tuple<Tract, Alert> TryGetTractOrAlert(this IMediator mediator, string tractId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetTract, tractId);
        }

        [NotNull]
        public static TractCoPlaintiff GetTractCoPlaintiff(this IMediator mediator, int tractCoPlaintiffId)
        {
            return mediator.Send(new GetSuitCaseTractCoPlaintiffById.Request(tractCoPlaintiffId)).Result;
        }

        [NotNull]
        public static TractCoPlaintiff GetTractCoPlaintiff(this IMediator mediator, string tractCoPlaintiffId)
        {
            var (tractCoPlaintiff, _) = TryGetTractCoPlaintiffOrAlert(mediator, tractCoPlaintiffId);
            if (tractCoPlaintiff is null)
            {
                throw new ArgumentException($"{nameof(GetTractCoPlaintiff)} received unchecked parameter '{tractCoPlaintiffId}'");
            }
            return tractCoPlaintiff;
        }

        [CanBeNull]
        private static TractCoPlaintiff TryGetTractCoPlaintiff(this IMediator mediator, int tractCoPlaintiffId)
        {
            return mediator.Send(new TryGetSuitCaseTractCoPlaintiffById.Request(tractCoPlaintiffId)).Result;
        }

        [NotNull]
        public static Tuple<TractCoPlaintiff, Alert> TryGetTractCoPlaintiffOrAlert(this IMediator mediator, string tractCoPlaintiffId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetTractCoPlaintiff, tractCoPlaintiffId);
        }

        [NotNull]
        public static TractCoPlaintiffAmount GetTractCoPlaintiffAmount(this IMediator mediator, string tractCoPlaintiffAmountId)
        {
            var (tractCoPlaintiffAmount, _) = TryGetTractCoPlaintiffAmountOrAlert(mediator, tractCoPlaintiffAmountId);
            if (tractCoPlaintiffAmount is null)
            {
                throw new ArgumentException($"{nameof(GetTractCoPlaintiffAmount)} received unchecked parameter '{tractCoPlaintiffAmountId}'");
            }
            return tractCoPlaintiffAmount;
        }

        [CanBeNull]
		public static TractCoPlaintiffAmount TryGetTractCoPlaintiffAmount(this IMediator mediator, int tractCoPlaintiffAmountId)
		{
			return mediator.Send(new TryGetSuitCaseTractCoPlaintiffAmountById.Request(tractCoPlaintiffAmountId)).Result;
		}

        [NotNull]
		public static Tuple<TractCoPlaintiffAmount, Alert> TryGetTractCoPlaintiffAmountOrAlert(this IMediator mediator, string tractCoPlaintiffAmountId)
		{
            return TryGetObjectByIntIdOrAlert(mediator, TryGetTractCoPlaintiffAmount, tractCoPlaintiffAmountId);
        }

        [NotNull]
        public static TractPropertyAccount GetTractPropertyAccount(this IMediator mediator, string tractPropertyAccountId)
        {
            var (tpa, _) = TryGetTractPropertyAccountOrAlert(mediator, tractPropertyAccountId);
            if (tpa is null)
            {
                throw new ArgumentException($"{nameof(GetTractPropertyAccount)} received unchecked parameter '{tractPropertyAccountId}'");
            }
            return tpa;
        }

        [CanBeNull]
		public static TractPropertyAccount TryGetTractPropertyAccount(this IMediator mediator, int tractPropertyAccountId)
		{
			return mediator.Send(new TryGetSuitCaseTractPropertyAccountById.Request(tractPropertyAccountId)).Result;
		}

        [NotNull]
        public static Tuple<TractPropertyAccount, Alert> TryGetTractPropertyAccountOrAlert(this IMediator mediator, string tractPropertyAccountId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetTractPropertyAccount, tractPropertyAccountId);
        }

        [NotNull]
        public static TractTaxRecord GetTractTaxRecord(this IMediator mediator, string tractTaxRecordId)
        {
            var (tractTaxRecord, _) = TryGetTractTaxRecordOrAlert(mediator, tractTaxRecordId);
            if (tractTaxRecord is null)
            {
                throw new ArgumentException($"{nameof(GetTractTaxRecord)} received unchecked parameter '{tractTaxRecordId}'");
            }
            return tractTaxRecord;
        }

        [CanBeNull]
        private static TractTaxRecord TryGetTractTaxRecord(this IMediator mediator, int tractTaxRecordId)
		{
			return mediator.Send(new TryGetSuitCaseTractPropertyAccountTaxRecordById.Request(tractTaxRecordId)).Result;
		}

        [NotNull]
        public static Tuple<TractTaxRecord, Alert> TryGetTractTaxRecordOrAlert(this IMediator mediator, string tractTaxRecordId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetTractTaxRecord, tractTaxRecordId);
        }

        [NotNull]
        public static WorkingSet GetWorkingSet(this IMediator mediator, string workingSetId)
        {
            var (workingSet, _) = TryGetWorkingSetOrAlert(mediator, workingSetId);
            if (workingSet is null)
            {
                throw new ArgumentException($"{nameof(GetWorkingSet)} received unchecked parameter '{workingSetId}'");
            }
            return workingSet;
        }

        [CanBeNull]
		public static WorkingSet TryGetWorkingSet(this IMediator mediator, int workingSetId)
		{
			return mediator.Send(new TryGetWorkingSetById.Request(workingSetId)).Result;
		}

        [NotNull]
        public static Tuple<WorkingSet, Alert> TryGetWorkingSetOrAlert(this IMediator mediator, string workingSetId)
        {
            return TryGetObjectByIntIdOrAlert(mediator, TryGetWorkingSet, workingSetId);
        }

        [CanBeNull]
		public static WorkingSet TryGetWorkingSetByWorkingSetTypeAndReferenceIdAndOwner(this IMediator mediator, WorkingSetType workingSetType, int referenceId, User owner)
		{
			return mediator.Send(new TryGetWorkingSetByWorkingSetTypeAndReferenceIdAndOwner.Request(workingSetType, referenceId, owner)).Result;
		}

		[CanBeNull]
		public static RavenWorkOrder TryGetWorkOrderByWorkOrderNumber(this IMediator mediator, string workOrderNumber)
		{
			return mediator.Send(new GetWorkOrderByWorkOrderNumber.Request(workOrderNumber)).Result;
        }

        [NotNull]
        public static JurisdictionDataloadMappingCodes GetJurisdictionDataloadMappingCodes(this IMediator mediator, [NotNull] string jurisdictionKey)
        {
            return mediator.Send(new GetDataloadMappingCodes.Request(jurisdictionKey)).Result;
        }

        public static bool TryParseWorkOrderEventId(this IMediator mediator, string requestWorkOrderEventId, out RavenWorkOrder workOrder, out WorkOrderEvent workOrderEvent, out Alert alert)
        {
            workOrder = null;
            workOrderEvent = null;
            var parts = WorkOrderEvent.SplitId(requestWorkOrderEventId);
            if (string.IsNullOrEmpty(parts.Item1) || string.IsNullOrEmpty(parts.Item2))
            {
                alert = Alert.Failure("Invalid work order event id '" + requestWorkOrderEventId + "'");
                return false;
            }
            var workOrderNumber = parts.Item1;
            workOrder = mediator.TryGetWorkOrderByWorkOrderNumber(workOrderNumber);
            if (workOrder is null)
            {
                alert = Alert.Failure("Work order " + workOrderNumber + " not found.");
                return false;
            }

            if (workOrder.Events is null)
            {
                alert = Alert.Failure("Work order " + workOrderNumber + " has no events.");
                return false;
            }

            var eventId = parts.Item2;
            workOrderEvent = workOrder.Events.SingleOrDefault(x => x.Id == eventId);
            if (workOrderEvent is null)
            {
                alert = Alert.Failure("Work order " + workOrderNumber + " does not have the event you are looking for.");
                return false;
            }

            alert = null;
            return true;
        }

        [NotNull]
		public static Notification WriteFile(this IMediator mediator, string filePath, string content)
		{
			return mediator.Send(new WriteFile.Request(filePath, content)).Result;
		}

		[NotNull]
		public static Notification WritePipeDelimitedFile(this IMediator mediator, IEnumerable<Record> records, bool includeHeaders, string filePath)
		{
			return mediator.Send(new WritePipeDelimitedFile.Request(records, includeHeaders, filePath)).Result;
        }

        [DebuggerStepThrough]
        [NotNull]
        private static Tuple<T, Alert> TryGetObjectByIntIdOrAlert<T>(this IMediator mediator, Func<IMediator,int,T> getter, string id) where T : DomainEntity
        {
            if (!int.TryParse(id, out var intId))
            {
                return new Tuple<T, Alert>(null, Alert.GetInvalidIdAlert(id));
            }

            var item = getter(mediator, intId);
            if (item is null)
            {
                return new Tuple<T, Alert>(null, Alert.GetIdInvalidForTypeAlert<T>(id));
            }
            return new Tuple<T, Alert>(item, null);
        }

        [DebuggerStepThrough]
        [NotNull]
        private static Tuple<T, Alert> TryGetObjectByIntIdOrKeyOrAlert<T>(this IMediator mediator, Func<IMediator, Identifier, T> getter, string idOrKey) where T : DomainEntity
        {
            var item = getter(mediator, new Identifier(idOrKey));
            if (item is null)
            {
                return new Tuple<T, Alert>(null, Alert.GetIdInvalidForTypeAlert<T>(idOrKey));
            }
            return new Tuple<T, Alert>(item, null);
        }
    }
}