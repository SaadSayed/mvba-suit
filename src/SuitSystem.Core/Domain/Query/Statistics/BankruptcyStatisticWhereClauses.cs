using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using JetBrains.Annotations;

using NHibernate.Criterion;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public interface IBankruptcyStatisticWhereClause
	{
		int QueryOrder { get; }
		Expression<Func<BankruptcyStatistic, bool>> Apply(Expression<Func<BankruptcyStatistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate);
		bool Matches(StatisticRequest statisticRequest);
	}

	[UsedImplicitly]
	public class JurisdictionCodeBankruptcyStatisticWhereClause : IBankruptcyStatisticWhereClause
	{
		public int QueryOrder => 10;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return true;
		}

		public Expression<Func<BankruptcyStatistic, bool>> Apply(Expression<Func<BankruptcyStatistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			return s => s.JurisdictionCode == statisticRequest.Jurisdiction.JurisdictionCode;
		}
	}

	[UsedImplicitly]
	public class BankruptcyByReportTypeStatisticWhereClause : IBankruptcyStatisticWhereClause
	{
		public static readonly HashSet<DocumentType> Documents;

		static BankruptcyByReportTypeStatisticWhereClause()
		{
			var documentCategories = new HashSet<DocumentCategory>
			                         {
				                         DocumentCategory.BankruptcyClaims,
				                         DocumentCategory.BankruptcyClientLetters,
				                         DocumentCategory.BankruptcyObjectionsAndMotions
			                         };

			Documents = DocumentType.GetAll().Where(x => documentCategories.Contains(x.Category)).ToHashSet();
		}

		public int QueryOrder => 20;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return statisticRequest.StatisticReportSystemType == StatisticReportSystemType.Bankruptcy;
		}

		public Expression<Func<BankruptcyStatistic, bool>> Apply(Expression<Func<BankruptcyStatistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			var includeStatus = statisticRequest.StatisticReportTypes.Contains(StatisticReportType.BankruptcyStatus);
			var includeDocuments = statisticRequest.StatisticReportTypes.Contains(StatisticReportType.BankruptcyDocuments);
			var selectedDocuments = Documents.Where(x => statisticRequest.BankruptcyDocumentTypes.Contains(x)).ToList();
			Expression<Func<BankruptcyStatistic, bool>> caseEventTypeClause = s => s.Id == -1;
			switch (queryProcessorType)
			{
				case QueryProcessorType.NHibernate:
				{
					var haveStart = false;
					if (includeStatus)
					{
						Expression<Func<BankruptcyStatistic, bool>> statusFunction = s =>
							s.CaseEventType != SuitCaseEventType.DocumentCreated;
						caseEventTypeClause = statusFunction;
						haveStart = true;
					}
					if (includeDocuments)
					{
						Expression<Func<BankruptcyStatistic, bool>> documentExpression = s =>
							s.CaseEventType == SuitCaseEventType.DocumentCreated &&
								s.DocumentType.IsIn(selectedDocuments);
						caseEventTypeClause = haveStart ? caseEventTypeClause.OrWith(documentExpression) : documentExpression;
					}
					// ReSharper restore CoVariantArrayConversion
					break;
				}
				case QueryProcessorType.Linq:
				{
					caseEventTypeClause = s =>
						includeStatus &&
						s.CaseEventType != SuitCaseEventType.DocumentCreated ||
							includeDocuments && 
							s.CaseEventType == SuitCaseEventType.DocumentCreated && selectedDocuments.Any(x => x == s.DocumentType);
					break;
				}
				default:
					throw new NotImplementedException("don't know how to build " + GetType().Name + " query for QueryProcessorType " + queryProcessorType);
			}
			return whereClause.AndWith(caseEventTypeClause, queryProcessorType);
		}
	}

	[UsedImplicitly]
	public class SubjurisdictionBankruptcyStatisticWhereClause : IBankruptcyStatisticWhereClause
	{
		public int QueryOrder => 30;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return !statisticRequest.AllSubjurisdictions;
		}

		public Expression<Func<BankruptcyStatistic, bool>> Apply(Expression<Func<BankruptcyStatistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			Expression<Func<BankruptcyStatistic, bool>> documentTypeClause;
			switch (queryProcessorType)
			{
				case QueryProcessorType.NHibernate:
				{
					documentTypeClause = s => s.Subjurisdiction.IsIn(statisticRequest.Subjurisdictions.Cast<object>().ToArray());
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
	public class CreateDateFromBankruptcyStatisticWhereClause : IBankruptcyStatisticWhereClause
	{
		public int QueryOrder => 40;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return !(statisticRequest.CreateDateFrom is null);
		}

		public Expression<Func<BankruptcyStatistic, bool>> Apply(Expression<Func<BankruptcyStatistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			Expression<Func<BankruptcyStatistic, bool>> dateClause = s => s.CreateDate >= statisticRequest.CreateDateFrom;
			whereClause = whereClause.AndWith(dateClause, queryProcessorType);
			return whereClause;
		}
	}

	[UsedImplicitly]
	public class CreateDateToBankruptcyStatisticWhereClause : IBankruptcyStatisticWhereClause
	{
		public int QueryOrder => 50;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return !(statisticRequest.CreateDateTo is null);
		}

		public Expression<Func<BankruptcyStatistic, bool>> Apply(Expression<Func<BankruptcyStatistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			Expression<Func<BankruptcyStatistic, bool>> dateClause = s => s.CreateDate <= statisticRequest.CreateDateTo;
			whereClause = whereClause.AndWith(dateClause, queryProcessorType);
			return whereClause;
		}
	}

	[UsedImplicitly]
	public class EventDateFromBankruptcyStatisticWhereClause : IBankruptcyStatisticWhereClause
	{
		public int QueryOrder => 60;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return !(statisticRequest.EventDateFrom is null);
		}

		public Expression<Func<BankruptcyStatistic, bool>> Apply(Expression<Func<BankruptcyStatistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
		{
			Expression<Func<BankruptcyStatistic, bool>> dateClause = s => s.EventDate >= statisticRequest.EventDateFrom;
			whereClause = whereClause.AndWith(dateClause, queryProcessorType);
			return whereClause;
		}
	}

	[UsedImplicitly]
	public class EventDateToBankruptcyStatisticWhereClause : IBankruptcyStatisticWhereClause
	{
		public int QueryOrder => 70;

		public bool Matches(StatisticRequest statisticRequest)
		{
			return !(statisticRequest.EventDateTo is null);
		}

		public Expression<Func<BankruptcyStatistic, bool>> Apply(Expression<Func<BankruptcyStatistic, bool>> whereClause, StatisticRequest statisticRequest, QueryProcessorType queryProcessorType = QueryProcessorType.NHibernate)
        {
            Expression<Func<BankruptcyStatistic, bool>> dateClause = s => s.EventDate <= statisticRequest.EventDateTo;
			whereClause = whereClause.AndWith(dateClause, queryProcessorType);
			return whereClause;
		}
	}
}