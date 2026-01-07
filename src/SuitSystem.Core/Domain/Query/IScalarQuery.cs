using System;
using System.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Domain.Query
{
	public interface IScalarQuery<in T>
	{
		Func<T, bool> LinqQuery { get; }
		string SqlQuery { get; }
	}

	public class CountDefendantAnswersScalarQuery : IScalarQuery<Answer>
	{
		public string SqlQuery => "select COUNT(*) from DefendantAnswer";
		public Func<Answer, bool> LinqQuery
		{
			get { return x => true; }
		}
	}

	public class CountCasesWithControlNumberScalarQuery : IScalarQuery<Case>
	{
		private readonly string _controlNumber;

		public CountCasesWithControlNumberScalarQuery(string controlNumber)
		{
			_controlNumber = controlNumber.EscapeSqlSpecials();
		}

		public string SqlQuery => $"select count(*) from [Case] where ControlNumber = '{_controlNumber}'";
		public Func<Case, bool> LinqQuery
		{
			get { return x => x.ControlNumber == _controlNumber; }
		}
	}

	public class CountCasesWithCauseListControlNumberScalarQuery : IScalarQuery<Case>
	{
		private readonly string _controlNumber;

		public CountCasesWithCauseListControlNumberScalarQuery(string controlNumber)
		{
			_controlNumber = controlNumber.EscapeSqlSpecials();
		}

		public string SqlQuery => $"select count(*) from [Case] where CauseListControlNumber = '{_controlNumber}'";
		public Func<Case, bool> LinqQuery
		{
			get { return x => x.ControlNumber == _controlNumber; }
		}
	}

	public class CountCasesWithIdScalarQuery : IScalarQuery<Case>
	{
		private readonly int _id;

		public CountCasesWithIdScalarQuery(int id)
		{
			_id = id;
		}

		public string SqlQuery => $"select count(*) from [Case] where Id = {_id}";
		public Func<Case, bool> LinqQuery
		{
			get { return x => x.Id == _id; }
		}
	}

	public class CountStatisticsForCaseScalarQuery : IScalarQuery<Statistic>
	{
		private readonly int _caseId;

// ReSharper disable once SuggestBaseTypeForParameter
		public CountStatisticsForCaseScalarQuery(Case @case)
		{
			_caseId = @case.Id;
		}

		public CountStatisticsForCaseScalarQuery(RavenSuitCase @case)
		{
			_caseId = @case.CaseId;
		}

		public string SqlQuery => $@"select 
case when exists (select top 1 Case_id from statistic where Case_id = {_caseId}) 
  then 1
  else 0
end ";
		public Func<Statistic, bool> LinqQuery
		{
			get { return x => x.Case.Id == _caseId; }
		}
	}

	public class CountNumEnvelopesWithIdScalarQuery : IScalarQuery<EFileTexasCaseFilingEnvelope>
	{
		private readonly int _envelopeId;

		public CountNumEnvelopesWithIdScalarQuery(int envelopeId)
		{
			_envelopeId = envelopeId;
		}

		public string SqlQuery => $@"select COUNT(*)
from EFileTexasCaseFilingEnvelope
where ID = {_envelopeId}
";
		public Func<EFileTexasCaseFilingEnvelope, bool> LinqQuery
		{
			get { return x => x.Id == _envelopeId; }
		}
	}

	public class CountEnvelopeQueuedButNotSentScalarQuery : IScalarQuery<EFileTexasCaseFilingEnvelope>
	{
		private readonly int _envelopeId;

		public CountEnvelopeQueuedButNotSentScalarQuery(int envelopeId)
		{
			_envelopeId = envelopeId;
		}

		public string SqlQuery => $@"select COUNT(*)
from EFileTexasCaseFilingEnvelope
where ID = {_envelopeId} and
DateSent is null and DateQueued is not null
";
		public Func<EFileTexasCaseFilingEnvelope, bool> LinqQuery
		{
			get { return x => x.Id == _envelopeId && x.Status == EFileTexasEnvelopeStatus.Queued; }
		}
	}

	public class CountSalesWithCaseScalarQuery : IScalarQuery<Sale>
	{
		private readonly int _caseId;

		public CountSalesWithCaseScalarQuery(int caseId)
		{
			_caseId = caseId;
		}

		public string SqlQuery => $@"select count(*)
from SaleCase sc
where sc.Case_id = {_caseId}
";
		public Func<Sale, bool> LinqQuery
		{
			get { return x => x.Cases.Any(y=>y.Id == _caseId); }
		}
	}
	public class CountSettingsWithCaseScalarQuery : IScalarQuery<SettingCase>
	{
		private readonly int _caseId;

		public CountSettingsWithCaseScalarQuery(int caseId)
		{
			_caseId = caseId;
		}

		public string SqlQuery => $@"select count(*)
from SettingCase sc
where sc.Case_id = {_caseId}
";
		public Func<SettingCase, bool> LinqQuery
		{
			get { return x => x.Case.Id == _caseId; }
		}
	}
}