using System;
using System.Linq;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Domain.Query
{
	public interface INonQuery
	{
		string SqlQuery { get; }
		void Execute(IRepository repository);
	}

	public class ReplaceSigningAttorneyOnAllBankruptcies : INonQuery
	{
		public ReplaceSigningAttorneyOnAllBankruptcies(int attorneyId)
		{
			SqlQuery = "update BankruptcyCase set SigningAttorney_id = "+attorneyId;
		}

		public void Execute(IRepository repository)
		{
		}

		public string SqlQuery { get; }
	}

	public class DatabaseUpdateNonQuery : INonQuery
	{
		public DatabaseUpdateNonQuery(string rawQuery)
		{
			SqlQuery = rawQuery;
		}

		public void Execute(IRepository repository)
		{
			throw new NotImplementedException();
		}

		public string SqlQuery { get; }
	}

	public class DeleteSuitCaseNonQuery : INonQuery
	{
		private readonly int _caseId;

		public DeleteSuitCaseNonQuery(int caseId, bool isAdmin)
		{
			_caseId = caseId;
			SqlQuery = string.Format(@"
declare @numSales int
declare @numSettings int

if ({1} = 1)
begin
	delete st
	from SaleTract st
	where st.Tract_id in (select t.id from tract t where t.Case_id = {0})

	delete sc
	from SaleCase sc
	where sc.Case_id = {0}
end

select @numSales = count(*)
from SaleCase sc
where sc.Case_id = {0}

if ({1} = 1)
begin
	delete sc
	from SettingCase sc
	where sc.Case_id = {0}
end

select @numSettings = count(*)
from SettingCase sc
where sc.Case_id = {0}

if (@numSales = 0 and @numSettings = 0)
begin

	delete ttr
	from TractTaxRecord ttr
	  join TractPropertyAccount tpa
		on tpa.Id = ttr.TractPropertyAccount_id
	  join Tract t
		on t.Id = tpa.Tract_id
	  where t.Case_id = {0}
    
	--

	delete usc
    from UserSelectedCase usc
    where usc.Case_Id = {0}

    --
   
	delete jtr
	from JudgmentTaxRecord jtr
	  join TractPropertyAccount tpa
		on tpa.Id = jtr.TractPropertyAccount_id
	  join Tract t
		on t.Id = tpa.Tract_id
	  where t.Case_id = {0}

	--

	delete tpa
	from TractPropertyAccount tpa
	  join Tract t
		on t.Id = tpa.Tract_id
	  where t.Case_id = {0}
     
	--

	delete dt
	from DefendantTract dt
	  join Tract t
		on dt.Tract_id = t.Id
	  where t.Case_id = {0}
    
	--

	delete nmct
	from NonMvbaClientTract nmct
	  join Tract t
		on nmct.Tract_id = t.Id
	  where t.Case_id = {0}

	--

	delete tcpa
	from TractCoPlaintiffAmount tcpa
	where tcpa.TractCoPlaintiff_id in (
		select tcp.Id
		from TractCoPlaintiff tcp
		join Tract t on tcp.Tract_id = t.Id
		where t.Case_id = {0}
	)

	--

	delete tcp
	from TractCoPlaintiff tcp
	where tcp.Tract_id in (select t.id from Tract t where t.Case_id = {0})

	--

	delete t
	from Tract t
	  where t.Case_id = {0}

	--

	delete c
	from Citation c
	  join Defendant d
		on c.Defendant_id = d.Id
	  where d.Case_id = {0}
    
	--

	delete da
	from DefendantAnswer da
	  join Defendant d
		on da.Defendant_id = d.Id
	  where d.Case_id = {0}

	--

	delete d
	from Defendant d
	  where d.Case_id = {0}
    
	--

	delete a
	from Answer a
	  where a.Case_id = {0}
    
	--

	delete ce
	from CaseEvent ce
	  where ce.Case_Id = {0}

	--

	delete cf
	from CaseFee cf
	  where cf.Case_Id = {0}

	--

	delete p
	from Party p
	  where p.Case_Id = {0}

	--

	delete csc
	from CaseSetCase csc
	  where csc.Case_Id = {0}

    --

	delete os
	from EFileTexasLeadDocumentOptionalService os
	  join EfileTexasDocument d
		on os.EFileTexasDocument_id = d.Id
	  join EFileTexasDocumentFiling df
		on d.EFileTexasDocumentFiling_id = df.Id
	  join EFileTexasCaseFilingEnvelope e
		on df.EFileTexasCaseFilingEnvelope_id = e.Id
	where e.Case_id = {0}

	--

	delete d
	from EfileTexasDocument d
	  join EFileTexasDocumentFiling df
		on d.EFileTexasDocumentFiling_id = df.Id
	  join EFileTexasCaseFilingEnvelope e
		on df.EFileTexasCaseFilingEnvelope_id = e.Id
	where e.Case_id = {0}

	--

	delete df
	from EFileTexasDocumentFiling df
	  join EFileTexasCaseFilingEnvelope e
		on df.EFileTexasCaseFilingEnvelope_id = e.Id
	where e.Case_id = {0}

	--

	delete ec
	from EFileTexasCaseFilingEnvelopeServiceContact ec
	where EFileTexasCaseFilingEnvelope_id in (select e.Id from EFileTexasCaseFilingEnvelope e where Case_id = {0})

	--

	delete ep
	from EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant ep
	where EFileTexasCaseFilingEnvelope_id in (select e.Id from EFileTexasCaseFilingEnvelope e where Case_id = {0})

	--

	delete
	from EFileTexasCaseFilingEnvelope
	where Case_id = {0}

	--

	delete c
	from [Case] c
	  where c.Id = {0}

	--

	delete s
	from Statistic s
	  where s.Case_id = {0}

end
", caseId, isAdmin ? "1" : "0");
		}

		public void Execute(IRepository repository)
		{
			repository.Delete(new Case{Id = _caseId});
			if (!EnvironmentExtensions.IsUITestEnvironment())
				throw new ApplicationException("This query can only run from a valid UI Test Environment. Check your environment variable in the settings file.");
		}

		public string SqlQuery { get; }
	}

	public class DeleteBankruptcyCaseNonQuery : INonQuery
	{
		private readonly int _bankruptcyCaseId;

		public DeleteBankruptcyCaseNonQuery(int bankruptcyCaseId)
		{
			_bankruptcyCaseId = bankruptcyCaseId;
			SqlQuery = string.Format(@"
begin

	delete btr
	from BankruptcyTaxRecord btr
	join BankruptcyPropertyAccount bpa on bpa.id = btr.BankruptcyPropertyAccount_id
	join BankruptcyTract bt on bt.id = bpa.BankruptcyTract_id
	where bt.BankruptcyCase_id = {0}

	--

	delete bctr
	from BankruptcyClaimTaxRecord bctr
	join BankruptcyPropertyAccount bpa on bpa.id = bctr.BankruptcyPropertyAccount_id
	join BankruptcyTract bt on bt.id = bpa.BankruptcyTract_id
	where bt.BankruptcyCase_id = {0}

	--

	delete bc
	from BankruptcyClaim bc
	join BankruptcyPropertyAccount bpa on bpa.id = bc.BankruptcyPropertyAccount_id
	join BankruptcyTract bt on bt.id = bpa.BankruptcyTract_id
	where bt.BankruptcyCase_id = {0}

	--

	delete bpa
	from BankruptcyPropertyAccount bpa
	join BankruptcyTract bt on bt.id = bpa.BankruptcyTract_id
	where bt.BankruptcyCase_id = {0}

	--

	delete bt
	from BankruptcyTract bt
	where bt.BankruptcyCase_id = {0}

	--

	delete bpa
	from BankruptcyParticipantAttorney bpa
	join BankruptcyAttorney ba on ba.Id = bpa.BankruptcyAttorney_id
	where ba.BankruptcyCase_id = {0}

	--

	delete ba
	from BankruptcyAttorney ba
	where ba.BankruptcyCase_id = {0}

	--

	delete pon
	from OtherName pon
	join Participant p on p.Id = pon.Participant_id
	where p.BankruptcyCase_id = {0}

	--

	delete p
	from Participant p
	where p.BankruptcyCase_id = {0}

	--

	delete bce
	from BankruptcyCaseEvent bce
	where bce.BankruptcyCase_id = {0}

	--

	delete bs
	from BankruptcyStatistic bs
	where bs.BankruptcyCase_id = {0}

	--

	delete c
	from Claimant c
	where c.BankruptcyCase_id = {0}

	--

	delete obn
	from OtherBusinessName obn
	where obn.BankruptcyCase_id = {0}

	--

	delete
	from BankruptcyCase
	where id = {0}
end
", bankruptcyCaseId);
		}

		public void Execute(IRepository repository)
		{
			repository.Delete(new BankruptcyCase{Id = _bankruptcyCaseId});
			if (!EnvironmentExtensions.IsUITestEnvironment())
				throw new NotImplementedException();
		}

		public string SqlQuery { get; }
	}

	public class SetCauseNumberForCaseStatistics : INonQuery
	{
		private readonly int _caseId;
		private readonly string _causeNumber;

		public SetCauseNumberForCaseStatistics(Case @case)
		{
			_causeNumber = @case.CauseNumber;
			_caseId = @case.Id;
		}

		public void Execute(IRepository repository)
		{
			var statistics = repository.GetAll(new GetStatisticsForCase(_caseId));
			foreach (var statistic in statistics)
			{
				statistic.CauseNumber = _causeNumber;
			}
		}

		public string SqlQuery
		{
			get
			{
				var sqlCauseNumber = _causeNumber.IsNullOrEmpty(true)
					? "NULL"
					: "'" + _causeNumber.EscapeSqlSpecials() + "'";
				return "update statistic set CauseNumber = "
					+ sqlCauseNumber + " where Case_id = " + _caseId;
			}
		}
	}
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security", "CA2100:Review SQL queries for security vulnerabilities")]
    public class SetBankruptcyCaseHash : INonQuery
	{
        private readonly int _bankruptcyCaseId;
        private readonly int _hash;

        public SetBankruptcyCaseHash(int bankruptcyCaseId, int hash)
        {
            _bankruptcyCaseId = bankruptcyCaseId;
            _hash = hash;
        }

		public void Execute(IRepository repository)
		{
			var bankruptcyCase = repository.Get<BankruptcyCase>(_bankruptcyCaseId);
            bankruptcyCase.Hash = _hash;
        }

		public string SqlQuery => $"update [bankruptcycase] set Hash = {_hash} where id = {_bankruptcyCaseId}";
    }


    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security", "CA2100:Review SQL queries for security vulnerabilities")]
    public class DeleteBankruptcyPropertyAccountStatistics : INonQuery
    {
        private readonly int _bankruptcyCaseId;
        private readonly int _bankruptcyPropertyAccountId;

        public DeleteBankruptcyPropertyAccountStatistics(int bankruptcyCaseId, int bankruptcyPropertyAccountId)
        {
            _bankruptcyCaseId = bankruptcyCaseId;
            _bankruptcyPropertyAccountId = bankruptcyPropertyAccountId;
        }

        public void Execute(IRepository repository)
        {
            var bankruptcyStatistics = repository.GetAll<BankruptcyStatistic>()
                .Where(x => x.BankruptcyCase.Id == _bankruptcyCaseId)
                .Where(x => x.PropertyAccount?.Id == _bankruptcyPropertyAccountId)
                .ToList();
            repository.DeleteAll(bankruptcyStatistics);
        }

        public string SqlQuery => $"delete bs from BankruptcyStatistic bs where bs.BankruptcyCase_id = {_bankruptcyCaseId} and bs.PropertyAccount_id = {_bankruptcyPropertyAccountId}";
    }

}