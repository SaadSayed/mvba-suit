using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using JetBrains.Annotations;

using NHibernate.Criterion;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public interface ISuitStatisticWhereClause
	{
		int QueryOrder { get; }
		Expression<Func<Statistic, bool>> Apply(Expression<Func<Statistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate);
		bool Matches(StatisticRequest statisticRequest);
	}

	[UsedImplicitly]
	public class SuitTypeSuitStatisticWhereClause : ISuitStatisticWhereClause
	{
		public int QueryOrder => 0;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return statisticRequest.StatisticReportSystemType == StatisticReportSystemType.Suit;
		}

		public Expression<Func<Statistic, bool>> Apply(Expression<Func<Statistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			var needSuit = statisticRequest.SuitTypes.Contains(SuitType.Suit);
			var needIntervention = statisticRequest.SuitTypes.Contains(SuitType.Intervention);
			var needTaxWarrant = statisticRequest.SuitTypes.Contains(SuitType.TaxWarrant);

			// all 3
			if (needSuit && needIntervention && needTaxWarrant)
			{
				return s => s.SuitType == SuitType.Suit || s.SuitType == SuitType.Intervention || s.SuitType == SuitType.TaxWarrant;
			}

			// any 2
			if (needSuit && needIntervention)
			{
				return s => s.SuitType == SuitType.Suit || s.SuitType == SuitType.Intervention;
			}
			if (needSuit && needTaxWarrant)
			{
				return s => s.SuitType == SuitType.Suit || s.SuitType == SuitType.TaxWarrant;
			}
			if (needIntervention && needTaxWarrant)
			{
				return s => s.SuitType == SuitType.Intervention || s.SuitType == SuitType.TaxWarrant;
			}

			// any single
			if (needSuit)
			{
				return s => s.SuitType == SuitType.Suit;
			}
			if (needIntervention)
			{
				return s => s.SuitType == SuitType.Intervention;
			}
			if (needTaxWarrant)
			{
				return s => s.SuitType == SuitType.TaxWarrant;
			}

			// no filter, take them all
			return s => s.SuitType != null; // *** do not replace != with is check here
		}
	}

	[UsedImplicitly]
	public class JurisdictionCodeSuitStatisticWhereClause : ISuitStatisticWhereClause
	{
		public int QueryOrder => 10;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return !(statisticRequest.Jurisdiction is null);
		}

		public Expression<Func<Statistic, bool>> Apply(Expression<Func<Statistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			Expression<Func<Statistic, bool>> expression = s => s.JurisdictionCode == statisticRequest.Jurisdiction.JurisdictionCode;
			return whereClause.AndWith(expression, queryProcessorType);
		}
	}

	[UsedImplicitly]
	public class DefendantPerCaseEventTypeSuitStatisticWhereClause : ISuitStatisticWhereClause
	{
		private static readonly DocumentType[] DefendantPerCaseDocuments =
		{
			DocumentType.AbstractOfJudgment, DocumentType.CertifiedTaxAffidavit,
			DocumentType.DismissalMotionAndOrderCostsPaid, DocumentType.DismissalForWantOfProsecution,
			DocumentType.PleaOfIntervention, DocumentType.LisPendens,
			DocumentType.Nonsuit, DocumentType.OrderOfSale,
			DocumentType.PartialDismissal, DocumentType.PartialReleaseOfJudgment,
			DocumentType.Petition, DocumentType.ReleaseOfJudgment,
			DocumentType.ReleaseOfLisPendens, DocumentType.Judgment,
			DocumentType.CourtCostsJudgment, DocumentType.TakeNothingJudgment,
			DocumentType.WritOfExecution, DocumentType.AdLitemReport,
            
            DocumentType.MotionAppointingAttorneyAdLitem,
            DocumentType.OrderApprovingFeeForAttorneyAdLitem,
            DocumentType.StatementOfEvidence,
            DocumentType.DismissalMotionAndOrderWithCostsDue,
            DocumentType.DismissalAndDissolution,
            DocumentType.MotionAndOrderToRetain,
            DocumentType.OrderAppointingAttorneyAdLitem,
            DocumentType.PartialNonSuit
        };
		private static readonly List<DocumentType> DefendantPerDocumentDocuments;
		private static readonly List<DocumentType> DefendantPerDocumentLetters = new List<DocumentType>();
		public static readonly HashSet<DocumentType> LetterDocuments;
		public static readonly HashSet<DocumentType> NonLetterDocuments;
		public static readonly HashSet<SuitCaseEventType> CaseEvents;

		static DefendantPerCaseEventTypeSuitStatisticWhereClause()
		{
			CaseEvents = new HashSet<SuitCaseEventType>
			             {
				             SuitCaseEventType.SuitFiled,
				             SuitCaseEventType.CaseDismissed,
				             SuitCaseEventType.JudgmentReleased,
				             SuitCaseEventType.JudgmentTaken,
				             SuitCaseEventType.CourtCostsJudgmentTaken,
				             SuitCaseEventType.TakeNothingJudgmentTaken
			             };
			DefendantPerDocumentDocuments = new List<DocumentType> // seems related to IVerifyThatDefendantsWereSelected
			                                {
				                                DocumentType.Citation,
				                                DocumentType.CitationByPosting,
				                                DocumentType.CitationByPublication,
				                                DocumentType.Rule106MotionAndOrder,
				                                DocumentType.MilitaryServiceAffidavit,
                                                DocumentType.RequiredInitialDisclosures
			                                };
			var letterCategories = new HashSet<DocumentCategory>
			                       {
				                       DocumentCategory.PreSuitLetters,
				                       DocumentCategory.SuitLetters,
				                       DocumentCategory.NoticeOfTrial
			                       };

			DefendantPerDocumentDocuments.AddRange(DocumentType.GetAll().Where(x => x.Category == DocumentCategory.TaxWarrants));
			DefendantPerDocumentLetters.AddRange(DocumentType.GetAll().Where(x => letterCategories.Contains(x.Category)));

			LetterDocuments = DefendantPerDocumentLetters
				.Where(x => letterCategories.Contains(x.Category))
				.ToHashSet();
			NonLetterDocuments = DocumentType.GetAll()
				.Where(x => !letterCategories.Contains(x.Category))
				.Where(x => x.Category != DocumentCategory.SetList)
				.Where(x => x.Category != DocumentCategory.CertifiedMail)
				.Where(x => x.Category != DocumentCategory.CauseList)
				.Where(x => x.Category != DocumentCategory.Sales || x.Category == DocumentCategory.Sales && (x == DocumentType.SheriffsDeed || x == DocumentType.SheriffsReturn || x == DocumentType.OrderOfSale))
				.Where(x => !BankruptcyByReportTypeStatisticWhereClause.Documents.Contains(x))
				.Where(x => x != DocumentType.None)
				.Where(x => x != DocumentType.AdLitemAnswer)
				.Where(x => !x.Key.Equals("civilcaseinfosheet")) // obsolete document
				.ToHashSet();
		}

		public int QueryOrder => 20;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return statisticRequest.StatisticReportSystemType == StatisticReportSystemType.Suit;
		}

		public Expression<Func<Statistic, bool>> Apply(Expression<Func<Statistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			var includeStatus = statisticRequest.StatisticReportTypes.Contains(StatisticReportType.SuitStatus);
			var selectedSuitStatuses = CaseEvents.Where(x => statisticRequest.SuitStatusTypes.Contains(x)).ToList();
			var includeDocuments = statisticRequest.StatisticReportTypes.Contains(StatisticReportType.SuitDocuments);
			var selectedDefendantPerCaseDocuments = DefendantPerCaseDocuments.Where(x => statisticRequest.SuitDocumentTypes.Contains(x)).ToList();
			var selectedDefendantPerDocumentDocuments = DefendantPerDocumentDocuments.Where(x => statisticRequest.SuitDocumentTypes.Contains(x)).ToList();
			var includeLetters = statisticRequest.StatisticReportTypes.Contains(StatisticReportType.SuitLetters);
			var selectedDefendantPerDocumentLetters = DefendantPerDocumentLetters.Where(x => statisticRequest.SuitLetterTypes.Contains(x)).ToList();
			Expression<Func<Statistic, bool>> caseEventTypeClause = s => s.Id == -1;
			switch (queryProcessorType)
			{
				case QueryProcessorType.NHibernate:
				{
					var haveStart = false;
					if (includeStatus)
					{
						Expression<Func<Statistic, bool>> statusFunction = s =>
							s.CaseEventType.IsIn(selectedSuitStatuses);
						caseEventTypeClause = statusFunction;
						haveStart = true;
					}
					if (includeDocuments)
					{
						Expression<Func<Statistic, bool>> documentExpression = s =>
							s.CaseEventType == SuitCaseEventType.DocumentCreated &&
							s.DocumentType.IsIn(selectedDefendantPerCaseDocuments) ||
								s.DocumentType.IsIn(selectedDefendantPerDocumentDocuments);
						caseEventTypeClause = haveStart ? caseEventTypeClause.OrWith(documentExpression) : documentExpression;
						haveStart = true;
					}
					if (includeLetters)
					{
						Expression<Func<Statistic, bool>> letterExpression = s => s.DocumentType.IsIn(selectedDefendantPerDocumentLetters);
						caseEventTypeClause = haveStart ? caseEventTypeClause.OrWith(letterExpression) : letterExpression;
					}
					// ReSharper restore CoVariantArrayConversion
					break;
				}
				case QueryProcessorType.Linq:
				{
					caseEventTypeClause = s =>
						includeStatus &&
						selectedSuitStatuses.Any(x => x == s.CaseEventType) ||
							includeDocuments &&
							(
								s.CaseEventType == SuitCaseEventType.DocumentCreated &&
								selectedDefendantPerCaseDocuments.Any(x => x == s.DocumentType) || selectedDefendantPerDocumentDocuments.Any(x => x == s.DocumentType)
							) ||
							includeLetters && selectedDefendantPerDocumentLetters.Any(x => x == s.DocumentType);
					break;
				}
				default:
					throw new NotImplementedException("don't know how to build " + GetType().Name + " query for QueryProcessorType " + queryProcessorType);
			}
			return whereClause.AndWith(caseEventTypeClause, queryProcessorType);
		}
	}

	[UsedImplicitly]
	public class SubjurisdictionSuitStatisticWhereClause : ISuitStatisticWhereClause
	{
		public int QueryOrder => 30;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return !statisticRequest.AllSubjurisdictions;
		}

		public Expression<Func<Statistic, bool>> Apply(Expression<Func<Statistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			Expression<Func<Statistic, bool>> documentTypeClause;
			switch (queryProcessorType)
			{
				case QueryProcessorType.NHibernate:
				{
// ReSharper disable once CoVariantArrayConversion
					documentTypeClause = s => s.Subjurisdiction.IsIn(statisticRequest.Subjurisdictions.ToArray());
					break;
				}
				case QueryProcessorType.Linq:
				{
					documentTypeClause = s => statisticRequest.Subjurisdictions.Any(x => x == s.Subjurisdiction);
					break;
				}
				default:
					throw new NotImplementedException("don't know how to build " + GetType().Name + " query for QueryProcessorType " + queryProcessorType);
			}
			return whereClause.AndWith(documentTypeClause, queryProcessorType);
		}
	}

	[UsedImplicitly]
	public class CreateDateFromSuitStatisticWhereClause : ISuitStatisticWhereClause
	{
		public int QueryOrder => 40;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return statisticRequest.CreateDateFrom.HasValue;
		}

		public Expression<Func<Statistic, bool>> Apply(Expression<Func<Statistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			Expression<Func<Statistic, bool>> dateClause = s => s.CreateDate >= statisticRequest.CreateDateFrom;
			whereClause = whereClause.AndWith(dateClause, queryProcessorType);
			return whereClause;
		}
	}

	[UsedImplicitly]
	public class CreateDateToSuitStatisticWhereClause : ISuitStatisticWhereClause
	{
		public int QueryOrder => 50;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return statisticRequest.CreateDateTo.HasValue;
		}

		public Expression<Func<Statistic, bool>> Apply(Expression<Func<Statistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			Expression<Func<Statistic, bool>> dateClause = s => s.CreateDate <= statisticRequest.CreateDateTo;
			whereClause = whereClause.AndWith(dateClause, queryProcessorType);
			return whereClause;
		}
	}

	[UsedImplicitly]
	public class EventDateFromSuitStatisticWhereClause : ISuitStatisticWhereClause
	{
		public int QueryOrder => 60;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return statisticRequest.EventDateFrom.HasValue;
		}

		public Expression<Func<Statistic, bool>> Apply(Expression<Func<Statistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			Expression<Func<Statistic, bool>> dateClause = s => s.EventDate != null && s.EventDate >= statisticRequest.EventDateFrom || // *** do not replace != with is check here
			                                                    s.EventDate == null && s.CreateDate >= statisticRequest.EventDateFrom;  // *** do not replace == with is here
			whereClause = whereClause.AndWith(dateClause, queryProcessorType);
			return whereClause;
		}
	}

	[UsedImplicitly]
	public class EventDateToSuitStatisticWhereClause : ISuitStatisticWhereClause
	{
		public int QueryOrder => 70;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return statisticRequest.EventDateTo.HasValue;
		}

		public Expression<Func<Statistic, bool>> Apply(Expression<Func<Statistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			Expression<Func<Statistic, bool>> dateClause = s => s.EventDate != null && s.EventDate <= statisticRequest.EventDateTo || // *** do not replace != with is check here
			                                                    s.EventDate == null && s.CreateDate <= statisticRequest.EventDateTo;  // *** do not replace == with is here
			whereClause = whereClause.AndWith(dateClause, queryProcessorType);
			return whereClause;
		}
	}
}