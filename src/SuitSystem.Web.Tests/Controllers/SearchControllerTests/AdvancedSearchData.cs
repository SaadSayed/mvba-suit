using System;
using System.Collections.Generic;
using System.Linq;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;

using IEnumerableExtensions = System.Collections.IEnumerableExtensions;

namespace SuitSystem.Web.Tests.Controllers.SearchControllerTests
{
	public static class AdvancedSearchData
	{
		public static void Populate(bool createCasesInSqlServer=false)
		{
			var jurisdiction = TestObjects.GetOrCreateJurisdiction("L001");

            var ravenSuitCases = new List<RavenSuitCase>
			{
				new RavenSuitCase
				{
					CaseId = 1,
					DefendantStyling = "D1",
					PlaintiffStyling = "P1",
					FilingCountyId = 2002,
					FilingCourtId = 1094,
					CaseStatus = SuitCaseStatusType.Pending.Key,
					SuitType = SuitType.Suit.Key,
					ControlNumber = "LGSSSW",
					CauseNumber = "3-41436",
					DateFiled = "5/29/2014".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					CreateDate = "4/2/2012 21:09:06".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					Answers = Array.Empty<RavenSuitDefendantAnswer>(),
					Jurisdictions = new []{ jurisdiction.Key }
				},
				new RavenSuitCase
				{
					CaseId = 4,
					DefendantStyling = "D2",
					PlaintiffStyling = "P2",
					FilingCountyId = 2002,
					FilingCourtId = 1084,
					CaseStatus = SuitCaseStatusType.Judgment.Key,
					SuitType = SuitType.Intervention.Key,
					ControlNumber = "PRSSSW",
					CauseNumber = "5-61436",
					DateFiled = "5/29/2015 21:09:06".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					CreateDate = "4/2/2014 21:09:06".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					JudgmentDate = "8/2/2015 21:09:06".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					JudgmentType = JudgmentType.CourtCostsJudgment.Key,
					Answers = Array.Empty<RavenSuitDefendantAnswer>(),
					Jurisdictions = new []{ "L011" }
				},
				new RavenSuitCase
				{
					CaseId = 7,
					DefendantStyling = "D3",
					PlaintiffStyling = "P3",
					FilingCountyId = 2009,
					FilingCourtId = 1031,
					CaseStatus = SuitCaseStatusType.Judgment.Key,
					SuitType = SuitType.Suit.Key,
					ControlNumber = "BMPSSW",
					CauseNumber = "8-06436",
					DateFiled = "8/29/2015".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					CreateDate = "4/2/2014".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					JudgmentDate = "10/2/2015".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					JudgmentType = JudgmentType.CourtCostsJudgment.Key,
					Answers = Array.Empty<RavenSuitDefendantAnswer>(),
					Jurisdictions = new []{ "L011", jurisdiction.Key }
				}
			};

            if (createCasesInSqlServer)
            {
                var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
                var repository = IoCUtility.With(unitOfWork).GetInstance<IRepository>();
                foreach (var ravenSuitCase in ravenSuitCases)
                {
                    var @case = new Case
                    {
                        ControlNumber = ravenSuitCase.ControlNumber,
                        DateCreated = DateTime.Now
                    };
                    repository.Save(@case);

                    ravenSuitCase.CaseId = @case.Id;
                }
                unitOfWork.Commit();
            }

            var defendants = new[]
			{
				new RavenSuitCaseDefendant
				{
					DefendantId = 2,
					SuitCaseId = ravenSuitCases[0].CaseId,
					Name = "John Doe1",
					DefendantDescriptionWithCapacity = "John Doe1",
					ServiceAddress = null, // intentional
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = "6/2/2014".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
							CitationId = 10,
							Outcome = ServiceOutcomeType.Served,
							OutcomeDate = "6/12/2014".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
							ServiceType = ServiceType.PersonalService,
							HasBeenServed = true,
							IssueDate = "6/2/2014".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
							DefendantId = 2
						}
					},
					ServiceType = ServiceType.PersonalService
				},
				new RavenSuitCaseDefendant
				{
					DefendantId = 3,
					SuitCaseId = ravenSuitCases[0].CaseId,
					Name = "John Doe2",
					DefendantDescriptionWithCapacity = "John Doe2",
					ServiceAddress = new RavenAddressWithCountryAndCounty
					{
						Street = "700 Jeffrey Way",
						State = State.Texas,
						ZipCode = "78664"
					},
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = "7/6/2014".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
							CitationId = 10,
							Outcome = ServiceOutcomeType.Served,
							OutcomeDate = "7/12/2014".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
							ServiceType = ServiceType.CertifiedMail,
							HasBeenServed = true,
							IssueDate = "7/6/2014".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
							DefendantId = 3
						}
					},
					ServiceType = ServiceType.PersonalService
				},
				new RavenSuitCaseDefendant
				{
					DefendantId = 5,
					SuitCaseId = ravenSuitCases[1].CaseId,
					Name = "Pawn Doe1",
					DefendantDescriptionWithCapacity = "Pawn Doe1",
					ServiceAddress = new RavenAddressWithCountryAndCounty
					{
						Street = "700 Jeffrey Way",
						State = State.Texas,
						ZipCode = "78664"
					},
					CitationHistory = new[]
					{
						new RavenSuitDefendantCitation
						{
							CitationDate = "7/6/2014".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
							ServiceType = ServiceType.PersonalService,
							CitationId = 10,
							DefendantId = 5
						}
					},
					ServiceType = ServiceType.PersonalService
				},
				new RavenSuitCaseDefendant
				{
					DefendantId = 6,
					SuitCaseId = ravenSuitCases[1].CaseId,
					Name = "Pawn Doe2",
					DefendantDescriptionWithCapacity = "Pawn Doe2",
					ServiceAddress = new RavenAddressWithCountryAndCounty
					{
						Street = "700 Jeffrey Way",
						State = State.Texas,
						ZipCode = "78664"
					},
					CitationHistory = Array.Empty<RavenSuitDefendantCitation>(),
					ServiceType = ServiceType.PersonalService
				},
				new RavenSuitCaseDefendant
				{
					DefendantId = 8,
					SuitCaseId = ravenSuitCases[2].CaseId,
					Name = "Tom Doe1",
					DefendantDescriptionWithCapacity = "Tom Doe1",
					ServiceAddress = new RavenAddressWithCountryAndCounty
					{
						Street = "700 Jeffrey Way",
						State = State.Texas,
						ZipCode = "78664"
					},
					ServiceType = ServiceType.PersonalService
				},
				new RavenSuitCaseDefendant
				{
					DefendantId = 9,
					SuitCaseId = ravenSuitCases[2].CaseId,
					Name = "Tom Doe2",
					DefendantDescriptionWithCapacity = "Tom Doe2",
					ServiceAddress = new RavenAddressWithCountryAndCounty
					{
						Street = "700 Jeffrey Way",
						State = State.Texas,
						ZipCode = "78664"
					},
					CitationHistory = Array.Empty<RavenSuitDefendantCitation>(),
					ServiceType = ServiceType.PersonalService
				}
			};

			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
			using (var session = ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var ravenSuitCase in ravenSuitCases)
				{
					var itsDefendants = IEnumerableExtensions.Where<RavenSuitCaseDefendant>(defendants, x => x.SuitCaseId == ravenSuitCase.CaseId).ToList();
					// ReSharper disable once PossibleInvalidOperationException
					ravenSuitCase.CitationDates = itsDefendants.SelectMany(x => x.CitationHistory).Where(x => x.CitationDate.HasValue).Select(x => x.CitationDate.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC()).Distinct().ToArray();
					ravenSuitCase.AllOutcomes = GetAllOutcomes(itsDefendants);
					ravenSuitCase.LastOutcomes = GetLastOutcomes(itsDefendants);

					session.Store(ravenSuitCase);
				}
				foreach (var defendant in defendants)
				{
					session.Store(defendant);
				}
				session.SaveChanges("add test data from "+nameof(AdvancedSearchData));
			}

			// File.AppendAllText(PathUtility.FindFileInDirectory("web.config", "SuitSystem.Web"), Environment.NewLine);
		}

		private static string[] GetAllOutcomes(IEnumerable<RavenSuitCaseDefendant> itsDefendants)
		{
			return itsDefendants
				.Where(x => !x.Inactive)
				.SelectMany(x => x.CitationHistory)
				.Select(x => x.Outcome is null || string.IsNullOrEmpty(x.Outcome.Key) ? ServiceOutcomeType.NoOutcome.Key : x.Outcome.Key)
				.Distinct()
				.ToArray();
		}

		private static string[] GetLastOutcomes(IEnumerable<RavenSuitCaseDefendant> defendants)
		{
			var list = new List<string>();
			var citationList = defendants
				.Where(x => !x.Inactive)
				.SelectMany(x => x.CitationHistory)
				.GroupBy(x => x.DefendantId)
				.ToList();
			foreach (var citations in citationList)
			{
				var citation = citations.OrderByDescending(x => x.CitationDate).FirstOrDefault();
				if (!(citation is null))
				{
					list.Add(citation.Outcome is null || string.IsNullOrEmpty(citation.Outcome.Key) ? ServiceOutcomeType.NoOutcome.Key : citation.Outcome.Key);
				}
			}

			return list.Distinct().ToArray();
		}

		public static void PopulateBankruptcies()
		{
			var bankruptcyCases = new List<RavenBankruptcyCase>
			{
				new RavenBankruptcyCase
				{
					BankruptcyCaseId = 1,
					CaseNumber = "17-60162",
					AssetType = "unknownasset",
					CourtId = 14107192,
					Status = "pending",
					StatusDate = "3/1/2014".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					ChapterType = "7",
					DateFiled = "5/29/2014".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					CreateDate = "4/2/2012".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					CreatedBy = "denise",
					Claimants = new []
					{
						new RavenBankruptcyClaimant
						{
							JurisdictionKey = "L021",
							IsFullClaimant = false,
							Inactive = false,
							DisplayOrderNumber = 1,
							ClientNoticeStatus = "taxesowed",
							JurisdictionName = "Brazos County"
						},
						new RavenBankruptcyClaimant
						{
							JurisdictionKey = "L046",
							IsFullClaimant = false,
							Inactive = false,
							DisplayOrderNumber = 2,
							ClientNoticeStatus = "taxesowed",
							JurisdictionName = "Comal County"
						},
						new RavenBankruptcyClaimant
						{
							JurisdictionKey = "L165AD",
							IsFullClaimant = false,
							Inactive = false,
							DisplayOrderNumber = 3,
							ClientNoticeStatus = "",
							JurisdictionName = "Midland Central Appr Dist"
						},
						new RavenBankruptcyClaimant
						{
							JurisdictionKey = "L014",
							IsFullClaimant = false,
							Inactive = false,
							DisplayOrderNumber = 4,
							ClientNoticeStatus = "notaxes",
							JurisdictionName = "Bell Co Tax Appr Dist"
						}
					},
					History = new[]
					{
						new RavenBankruptcyCaseHistory
						{
							CaseHistoryId = 16670798,
							EventType = "comment",
							ReferenceId = null,
							CreateDate = "2012-05-30T13:52:24.0000000".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
							Details = "L165AD     12/10/2008     KAM 12/10/2008\r\n     Original Proof of Claim                  $228.11 BT         $235.08 TD\r\n",
							CreatedByUser= "denise",
							EventDate = "2012-05-30T13:52:24.0000000".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
							Document = DocumentType.ObjectionToPlanChapter11.Key
						}
					}
				},
				new RavenBankruptcyCase
				{
					BankruptcyCaseId = 2,
					CaseNumber = "19-80163",
					CourtId = 14107304,
					AssetType = "asset",
					Status = "planconfirmed",
					StatusDate = "3/1/2015".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					ChapterType = "13",
					DateFiled = "8/9/2017".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					CreateDate = "5/1/2016".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
					CreatedBy = "denise",
					Claimants = new []
					{
						new RavenBankruptcyClaimant
						{
							JurisdictionKey = "L014",
							IsFullClaimant = true,
							Inactive = false,
							DisplayOrderNumber = 1,
							ClientNoticeStatus = "notaxes",
							JurisdictionName = "Bell Co Tax Appr Dist"
						}
					},
					History = new []
					{
						new RavenBankruptcyCaseHistory
						{
							CaseHistoryId = 16670796,
							EventType = "comment",
							ReferenceId = null,
							CreateDate = "2016-05-31T13:52:24.0000000".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
							Details = "L165AD     12/10/2008     KAM 12/10/2008\r\n     Original Proof of Claim                  $228.11 BT         $235.08 TD\r\n",
							CreatedByUser= "denise",
							EventDate = "2016-05-31T13:52:24.0000000".GetDate().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
							Document = "noticeofappearance"
						}
					}
				}
			};

            // make sure jurisdictions exist
            foreach (var claimant in bankruptcyCases.SelectMany(@case => @case.Claimants))
            {
                TestObjects.GetOrCreateJurisdiction(claimant.JurisdictionKey, claimant.JurisdictionName);
            }

            var mediator = IoCUtility.GetInstance<IMediator>();
            foreach (var bankruptcy in bankruptcyCases)
            {
                mediator.SaveToRavenDb(bankruptcy);
            }

			// File.AppendAllText(PathUtility.FindFileInDirectory("web.config", "SuitSystem.Web"), Environment.NewLine);
		}
	}
}