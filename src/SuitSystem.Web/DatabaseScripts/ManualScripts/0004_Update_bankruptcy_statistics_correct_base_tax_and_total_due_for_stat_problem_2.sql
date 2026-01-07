
select *
from BankruptcyStatistic bs  
where DocumentType in ('adminexpenseclaim', 'proofofclaim')

-- 3121 bankruptcy statistics for claims

select StatisticProblemId, COUNT(*)
from BankruptcyStatistic bs  
where DocumentType in ('adminexpenseclaim', 'proofofclaim')
group by StatisticProblemId


-- How many BankruptcyStatistic records for claims have 
-- BankruptcyClaimTaxRecords

select bs.Id, bs.DocumentType, bs.CaseEventType, bs.CreateDate, bs.EventDate,
	   bs.BankruptcyCase_id, bs.PropertyAccount_id, bs.Subjurisdiction_id,
	   bs.BaseTax, bs.TotalDue, 
	   sum(IsNull(a.BaseTax,0)) CalcBaseTax, sum(IsNull(a.TotalDue,0)) CalcTotalDue
from BankruptcyStatistic bs
  left join ( select bt.BankruptcyCase_id, bctr.BankruptcyPropertyAccount_id,
					 bctr.Subjurisdiction_id, year(bc.DateFiled) YearFiled,
					 bctr.TaxYear, bctr.BaseTax, bctr.TotalDue
			  from BankruptcyCase bc
				join BankruptcyTract bt
				  on bc.Id = bt.BankruptcyCase_id
				join BankruptcyPropertyAccount bpa
				  on bt.Id = bpa.BankruptcyTract_id
				join BankruptcyClaimTaxRecord bctr
				  on bpa.Id = bctr.BankruptcyPropertyAccount_id
			) a
  on bs.BankruptcyCase_id = a.BankruptcyCase_id
  and bs.PropertyAccount_id = a.BankruptcyPropertyAccount_id
  and bs.Subjurisdiction_id = a.Subjurisdiction_id
where bs.DocumentType in ('proofofclaim', 'adminexpenseclaim')
  and bs.StatisticProblemId in (2, 3, 103)
group by bs.Id, bs.DocumentType, bs.CaseEventType, bs.CreateDate, bs.EventDate,
	   bs.BankruptcyCase_id, bs.PropertyAccount_id, bs.Subjurisdiction_id,
	   bs.BaseTax, bs.TotalDue
	   
-- 3121 rows matches the total number of BankruptcyStatistics for claims


-- Proof of claim and Admin Expense stats that were created using
-- all bankruptcy claim tax records, not just those applicable to the
-- particular claim type. Showing only those records that I can reproduce
-- the same BaseTax and TotalDue from the BankruptcyClaimTaxRecords.

select bs.Id, bs.DocumentType, bs.CaseEventType, bs.CreateDate, bs.EventDate,
	   bs.BankruptcyCase_id, bs.PropertyAccount_id, bs.Subjurisdiction_id,
	   bs.BaseTax, bs.TotalDue, 
	   sum(IsNull(a.BaseTax,0)) CalcBaseTax, sum(IsNull(a.TotalDue,0)) CalcTotalDue
from BankruptcyStatistic bs
  left join ( select bt.BankruptcyCase_id, bctr.BankruptcyPropertyAccount_id,
					 bctr.Subjurisdiction_id, year(bc.DateFiled) YearFiled,
					 bctr.TaxYear, bctr.BaseTax, bctr.TotalDue
			  from BankruptcyCase bc
				join BankruptcyTract bt
				  on bc.Id = bt.BankruptcyCase_id
				join BankruptcyPropertyAccount bpa
				  on bt.Id = bpa.BankruptcyTract_id
				join BankruptcyClaimTaxRecord bctr
				  on bpa.Id = bctr.BankruptcyPropertyAccount_id
			) a
  on bs.BankruptcyCase_id = a.BankruptcyCase_id
  and bs.PropertyAccount_id = a.BankruptcyPropertyAccount_id
  and bs.Subjurisdiction_id = a.Subjurisdiction_id
where bs.DocumentType in ('proofofclaim', 'adminexpenseclaim')
  and bs.StatisticProblemId in (2, 3, 103)
group by bs.Id, bs.DocumentType, bs.CaseEventType, bs.CreateDate, bs.EventDate,
	   bs.BankruptcyCase_id, bs.PropertyAccount_id, bs.Subjurisdiction_id,
	   bs.BaseTax, bs.TotalDue
having sum(IsNull(a.BaseTax,0)) = bs.BaseTax
  and sum(IsNull(a.TotalDue,0)) = bs.TotalDue

-- 3,093 stat records that match	

-- drop table #ClaimStatsToUpdate

select bs.Id
into #ClaimStatsToUpdate
from BankruptcyStatistic bs
  left join ( select bt.BankruptcyCase_id, bctr.BankruptcyPropertyAccount_id,
					 bctr.Subjurisdiction_id, year(bc.DateFiled) YearFiled,
					 bctr.TaxYear, bctr.BaseTax, bctr.TotalDue
			  from BankruptcyCase bc
				join BankruptcyTract bt
				  on bc.Id = bt.BankruptcyCase_id
				join BankruptcyPropertyAccount bpa
				  on bt.Id = bpa.BankruptcyTract_id
				join BankruptcyClaimTaxRecord bctr
				  on bpa.Id = bctr.BankruptcyPropertyAccount_id
			) a
  on bs.BankruptcyCase_id = a.BankruptcyCase_id
  and bs.PropertyAccount_id = a.BankruptcyPropertyAccount_id
  and bs.Subjurisdiction_id = a.Subjurisdiction_id
where bs.DocumentType in ('proofofclaim', 'adminexpenseclaim')
  and bs.StatisticProblemId in (2, 3, 103)
group by bs.Id, bs.DocumentType, bs.CaseEventType, bs.CreateDate, bs.EventDate,
	   bs.BankruptcyCase_id, bs.PropertyAccount_id, bs.Subjurisdiction_id,
	   bs.BaseTax, bs.TotalDue
having sum(IsNull(a.BaseTax,0)) = bs.BaseTax
  and sum(IsNull(a.TotalDue,0)) = bs.TotalDue
  
-- 3093 rows to update
  
   
select bs.Id, bs.DocumentType, bs.CaseEventType, bs.CreateDate, bs.EventDate,
	   bs.BankruptcyCase_id, bs.PropertyAccount_id, bs.Subjurisdiction_id,
	   bs.BaseTax, bs.TotalDue, 
	   sum(IsNull(a.BaseTax,0)) CalcBaseTax, sum(IsNull(a.TotalDue,0)) CalcTotalDue
from BankruptcyStatistic bs
  join #ClaimStatsToUpdate c
    on bs.Id = c.Id
  left join ( select bt.BankruptcyCase_id, bctr.BankruptcyPropertyAccount_id,
					 bctr.Subjurisdiction_id, year(bc.DateFiled) YearFiled,
					 bctr.TaxYear, bctr.BaseTax, bctr.TotalDue
			  from BankruptcyCase bc
				join BankruptcyTract bt
				  on bc.Id = bt.BankruptcyCase_id
				join BankruptcyPropertyAccount bpa
				  on bt.Id = bpa.BankruptcyTract_id
				join BankruptcyClaimTaxRecord bctr
				  on bpa.Id = bctr.BankruptcyPropertyAccount_id
			  where year(bc.DateFiled) >= bctr.TaxYear
			) a
  on bs.BankruptcyCase_id = a.BankruptcyCase_id
  and bs.PropertyAccount_id = a.BankruptcyPropertyAccount_id
  and bs.Subjurisdiction_id = a.Subjurisdiction_id
where bs.DocumentType = 'proofofclaim'
  and bs.StatisticProblemId in (2, 3, 103)
group by bs.Id, bs.DocumentType, bs.CaseEventType, bs.CreateDate, bs.EventDate,
	   bs.BankruptcyCase_id, bs.PropertyAccount_id, bs.Subjurisdiction_id,
	   bs.BaseTax, bs.TotalDue
  
-- 1896 proofs of claim to update

select bs.Id, bs.DocumentType, bs.CaseEventType, bs.CreateDate, bs.EventDate,
	   bs.BankruptcyCase_id, bs.PropertyAccount_id, bs.Subjurisdiction_id,
	   bs.BaseTax, bs.TotalDue, 
	   sum(IsNull(a.BaseTax,0)) CalcBaseTax, sum(IsNull(a.TotalDue,0)) CalcTotalDue
from BankruptcyStatistic bs
  join #ClaimStatsToUpdate c
    on bs.Id = c.Id
  left join ( select bt.BankruptcyCase_id, bctr.BankruptcyPropertyAccount_id,
					 bctr.Subjurisdiction_id, year(bc.DateFiled) YearFiled,
					 bctr.TaxYear, bctr.BaseTax, bctr.TotalDue
			  from BankruptcyCase bc
				join BankruptcyTract bt
				  on bc.Id = bt.BankruptcyCase_id
				join BankruptcyPropertyAccount bpa
				  on bt.Id = bpa.BankruptcyTract_id
				join BankruptcyClaimTaxRecord bctr
				  on bpa.Id = bctr.BankruptcyPropertyAccount_id
			  where year(bc.DateFiled) < bctr.TaxYear
			) a
  on bs.BankruptcyCase_id = a.BankruptcyCase_id
  and bs.PropertyAccount_id = a.BankruptcyPropertyAccount_id
  and bs.Subjurisdiction_id = a.Subjurisdiction_id
where bs.DocumentType = 'adminexpenseclaim'
  and bs.StatisticProblemId in (2, 3, 103)
group by bs.Id, bs.DocumentType, bs.CaseEventType, bs.CreateDate, bs.EventDate,
	   bs.BankruptcyCase_id, bs.PropertyAccount_id, bs.Subjurisdiction_id,
	   bs.BaseTax, bs.TotalDue
	   
-- 1,197 admin expense claims to update

-- 1,896 proof of claim records + 1,197 admin expense claim records = 3,093 (what we expect)


-- Update statements:

update upd
  set BaseTax = b.CalcBaseTax,
      TotalDue = b.CalcTotalDue,
      StatisticProblemId = b.StatisticProblemId + 200
from BankruptcyStatistic upd
  join ( select bs.Id, bs.StatisticProblemId, 
				sum(IsNull(a.BaseTax,0)) CalcBaseTax,
				sum(IsNull(a.TotalDue,0)) CalcTotalDue
		 from BankruptcyStatistic bs
		   join #ClaimStatsToUpdate c
			 on bs.Id = c.Id
		   left join ( select bt.BankruptcyCase_id, bctr.BankruptcyPropertyAccount_id,
				 			  bctr.Subjurisdiction_id, year(bc.DateFiled) YearFiled,
							  bctr.TaxYear, bctr.BaseTax, bctr.TotalDue
					   from BankruptcyCase bc
						 join BankruptcyTract bt
						   on bc.Id = bt.BankruptcyCase_id
						 join BankruptcyPropertyAccount bpa
						   on bt.Id = bpa.BankruptcyTract_id
						 join BankruptcyClaimTaxRecord bctr
						   on bpa.Id = bctr.BankruptcyPropertyAccount_id
					   where year(bc.DateFiled) >= bctr.TaxYear
					) a
			  on bs.BankruptcyCase_id = a.BankruptcyCase_id
			  and bs.PropertyAccount_id = a.BankruptcyPropertyAccount_id
			  and bs.Subjurisdiction_id = a.Subjurisdiction_id
		 where bs.DocumentType = 'proofofclaim'
		   and bs.StatisticProblemId in (2, 3, 103)
		 group by bs.Id, bs.StatisticProblemId
		) b
  on upd.Id = b.Id 
  
  -- 1896 rows updated
  

update upd
  set BaseTax = b.CalcBaseTax,
      TotalDue = b.CalcTotalDue,
      StatisticProblemId = b.StatisticProblemId + 200
from BankruptcyStatistic upd
  join ( select bs.Id, bs.StatisticProblemId,
                sum(IsNull(a.BaseTax,0)) CalcBaseTax,
                sum(IsNull(a.TotalDue,0)) CalcTotalDue
		 from BankruptcyStatistic bs
		   join #ClaimStatsToUpdate c
			 on bs.Id = c.Id
		   left join ( select bt.BankruptcyCase_id, bctr.BankruptcyPropertyAccount_id,
				  			  bctr.Subjurisdiction_id, year(bc.DateFiled) YearFiled,
							  bctr.TaxYear, bctr.BaseTax, bctr.TotalDue
					   from BankruptcyCase bc
						 join BankruptcyTract bt
						   on bc.Id = bt.BankruptcyCase_id
						 join BankruptcyPropertyAccount bpa
						   on bt.Id = bpa.BankruptcyTract_id
						 join BankruptcyClaimTaxRecord bctr
						   on bpa.Id = bctr.BankruptcyPropertyAccount_id
					   where year(bc.DateFiled) < bctr.TaxYear
					 ) a
			  on bs.BankruptcyCase_id = a.BankruptcyCase_id
			  and bs.PropertyAccount_id = a.BankruptcyPropertyAccount_id
			  and bs.Subjurisdiction_id = a.Subjurisdiction_id
		 where bs.DocumentType = 'adminexpenseclaim'
		   and bs.StatisticProblemId in (2, 3, 103)
		 group by bs.Id, bs.StatisticProblemId
        ) b
  on upd.Id = b.Id
  
  -- 1197 rows updated.

select StatisticProblemId, COUNT(*)
from BankruptcyStatistic
group by StatisticProblemId
order by StatisticProblemId
      
delete
from BankruptcyStatistic
where BaseTax = 0
  or TotalDue = 0
  
select StatisticProblemId, COUNT(*)
from BankruptcyStatistic
group by StatisticProblemId
order by StatisticProblemId
