namespace SuitSystem.Core.Domain.Query
{
	public interface IRawSqlQuery
	{
		string SqlQuery { get; }
	}

	public class DuplicateSuitsRawSqlQuery : IRawSqlQuery
	{
		public string SqlQuery => @"
select distinct c.SuitType, c.CauseNumber , c.ControlNumber, c.PlaintiffStyling, c.DefendantStyling, cty.Name FilingCounty, c.FileDate, c.DateCreated, c.Id CaseId,
       Case when sc1.Case_id is not null then 'InSale' else null end InSale,
       Case when sc2.Case_id is not null then 'InSetting' else null end InSetting,
	   'http://" + Constants.ServerName+@"/#/suitCase/' + Cast(c.Id as Varchar) CaseLink
from [Case] c
  join ( select SuitType, CauseNumber, c.FilingCounty_Id, COUNT(*) cases
		 from [Case] c
		 where CauseNumber is not null
 		 group by SuitType, CauseNumber, c.FilingCounty_id
		 having COUNT(*) > 1
		) b
    on c.CauseNumber = b.CauseNumber
    and c.FilingCounty_id = b.FilingCounty_id
  join County cty
    on c.FilingCounty_id = cty.Id
  left join SaleCase sc1
    on c.Id = sc1.Case_id
  left join SettingCase sc2
    on c.Id = sc2.Case_id
order by c.CauseNumber, c.FileDate, c.DateCreated";
	}

	public class SuitAccountReferencesRawSqlQuery : IRawSqlQuery
	{
		// ReSharper disable once MemberCanBePrivate.Global
		public string JurisdictionKey { get; }

		public SuitAccountReferencesRawSqlQuery(string jurisdictionKey)
		{
			JurisdictionKey = jurisdictionKey;
		}

		public string SqlQuery => @"
select 
       c.SuitType, c.CauseNumber , c.ControlNumber, c.PlaintiffStyling, c.DefendantStyling, cty.Name FilingCounty, c.FileDate as DateFiled, c.DateCreated, c.Id CaseId, c.JudgmentDate,
       (select count (*) from SaleCase sc where sc.Case_id = c.Id) Sales,
       (select count (*) from SettingCase sc2 where sc2.Case_id = c.Id) Settings,
       tpa.EnterprisePropertyAccountId as TpaEnterprisePropertyAccountId,
       tpa.AccountNumber, 
       CAST(tpa.Inactive AS INT)+CAST(t.InActive AS INT)+CAST(c.InActive AS INT) as Inactives, 
       j.JurisdictionCode
from TractPropertyAccount tpa
join Tract t on tpa.Tract_id = t.Id
join [case] c on t.Case_id = c.Id
join County cty on c.FilingCounty_id = cty.Id
join Jurisdiction j on tpa.Jurisdiction_id = j.Id
where j.[Key] = '"+JurisdictionKey+@"'
and c.CauseNumber is not null 
and (c.JudgmentDate is null or c.JudgmentType <> 'courtcostsjudgment')
order by JurisdictionCode, AccountNumber, Inactives asc, c.DateCreated asc";
	}

	public class BankruptcyAccountReferencesRawSqlQuery : IRawSqlQuery
	{
		// ReSharper disable once MemberCanBePrivate.Global
		public string JurisdictionKey { get; }

		public BankruptcyAccountReferencesRawSqlQuery(string jurisdictionKey)
		{
			JurisdictionKey = jurisdictionKey;
		}

		public string SqlQuery => @"
select 
	b.CaseNumber , b.CreateDate, b.DateFiled, b.Id CaseId, tpa.Id as PropertyAccountId,
	tpa.EnterprisePropertyAccountId as TpaEnterprisePropertyAccountId,
	tpa.AccountNumber, CAST(tpa.Inactive AS INT)+CAST(t.InActive AS INT) as Inactives, j.JurisdictionCode
from BankruptcyPropertyAccount tpa
join BankruptcyTract t on tpa.BankruptcyTract_id = t.Id
join [BankruptcyCase] b on t.BankruptcyCase_id = b.Id
join Jurisdiction j on tpa.Jurisdiction_id = j.Id
where j.[Key] = '"+JurisdictionKey+@"'
order by JurisdictionCode, AccountNumber, Inactives asc, b.CreateDate asc";
	}

	public class SuitAccountsInJurisdictionGroupedByPropertyAccountIdAndAccountNumberRawSqlQuery : IRawSqlQuery
	{
		private readonly int _jurisdictionId;

		// ReSharper disable once SuggestBaseTypeForParameter
		public SuitAccountsInJurisdictionGroupedByPropertyAccountIdAndAccountNumberRawSqlQuery(Jurisdiction jurisdiction)
		{
			_jurisdictionId = jurisdiction.Id;
		}

		public string SqlQuery => @"
select tpa.Id, AccountNumber
from TractPropertyAccount tpa
where Jurisdiction_Id = "+ _jurisdictionId+@"
group by tpa.id, AccountNumber" ;
	}

	public class LinkedSuitAccountsInJurisdictionRawSqlQuery : IRawSqlQuery
	{
		private readonly string _jurisdictionKey;

		// ReSharper disable once SuggestBaseTypeForParameter
		public LinkedSuitAccountsInJurisdictionRawSqlQuery(string jurisdictionKey)
		{
			_jurisdictionKey = jurisdictionKey;
		}

		public string SqlQuery => @"
select tpa.Id, AccountNumber, GeoNumber
from TractPropertyAccount tpa
join Jurisdiction j on j.Id = tpa.Jurisdiction_id
where EnterprisePropertyAccountId is not null and j.[Key] = '" + _jurisdictionKey + "'";
	}

	public class SuitAccountsInJurisdictionRawSqlQuery : IRawSqlQuery
	{
		private readonly string _jurisdictionKey;

		// ReSharper disable once SuggestBaseTypeForParameter
		public SuitAccountsInJurisdictionRawSqlQuery(string jurisdictionKey)
		{
			_jurisdictionKey = jurisdictionKey;
		}

		public string SqlQuery => @"
select tpa.Id, AccountNumber, GeoNumber
from TractPropertyAccount tpa
join Jurisdiction j on j.Id = tpa.Jurisdiction_id
where j.[Key] = '" + _jurisdictionKey + "'";
	}
	
	public class LinkedBankruptcyAccountsInJurisdictionRawSqlQuery : IRawSqlQuery
	{
		private readonly string _jurisdictionKey;

		// ReSharper disable once SuggestBaseTypeForParameter
		public LinkedBankruptcyAccountsInJurisdictionRawSqlQuery(string jurisdictionKey)
		{
			_jurisdictionKey = jurisdictionKey;
		}

		public string SqlQuery => @"
select tpa.Id, AccountNumber, GeoNumber
from BankruptcyPropertyAccount tpa
join Jurisdiction j on j.Id = tpa.Jurisdiction_id
where EnterprisePropertyAccountId is not null and j.[Key] ='" + _jurisdictionKey + "'";
	}

	public class BankruptcyAccountsInJurisdictionRawSqlQuery : IRawSqlQuery
	{
		private readonly string _jurisdictionKey;

		// ReSharper disable once SuggestBaseTypeForParameter
		public BankruptcyAccountsInJurisdictionRawSqlQuery(string jurisdictionKey)
		{
			_jurisdictionKey = jurisdictionKey;
		}

		public string SqlQuery => @"
select tpa.Id, AccountNumber, GeoNumber
from BankruptcyPropertyAccount tpa
join Jurisdiction j on j.Id = tpa.Jurisdiction_id
where j.[Key] ='" + _jurisdictionKey + "'";
	}

	public class RecentSuitActivityRawSqlQuery : IRawSqlQuery
	{
		public string SqlQuery => @"
select top 50
	ce.*, 
	c.ControlNumber, c.CauseNumber, 
	u.Alias, u.LoginName, u.FirstName, u.MiddleName, u.LastName
from CaseEvent ce
join [case] c on ce.Case_id = c.Id
join [User] u on u.Id = ce.CreatedBy_id
order by CreateDate desc";
	}

	public class BankruptcyAccountsInJurisdictionGroupedByPropertyAccountIdAndAccountNumberRawSqlQuery : IRawSqlQuery
	{
		private readonly int _jurisdictionId;

		// ReSharper disable once SuggestBaseTypeForParameter
		public BankruptcyAccountsInJurisdictionGroupedByPropertyAccountIdAndAccountNumberRawSqlQuery(Jurisdiction jurisdiction)
		{
			_jurisdictionId = jurisdiction.Id;
		}

		public string SqlQuery => @"
select bpa.Id, AccountNumber
from BankruptcyPropertyAccount bpa
where Jurisdiction_Id = "+_jurisdictionId+@"
group by bpa.id, AccountNumber ";
	}
}