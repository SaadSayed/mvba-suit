

-- How many cases have a hash of zero when we start?

select count(*)
from [Case]
where Hash = 0

-- 26

-- Confirm that no cases with CaseStatus presuit have cause numbers

select c.ControlNumber, CauseNumber, CaseStatus
from [Case] c
where c.CaseStatus = 'presuit'
  and c.CauseNumber is not null
order by c.CaseStatus

-- None. That's good. Presuits should not have cause numbers.


-- Confirm that there are no Case Fees for presuits to be
-- filed in Reeves or Ward counties that have a CaseFee.Type of null
-- or a CaseFee.Type that is not titleresearchfee. If so, this makes it 
-- easier to query because I can assume all fees apply.

select c.ControlNumber, c.SuitType, c.CauseNumber,
			   IsNull(cf.Type,'') "Case Fee Type",
			   IsNull(cf.Description, '') "Case Fee Description", IsNull(cf.Amount, 0) FeeAmount,
			   case when cf.Id is null then 0 else 1 end FeeRecords
from [Case] c
  join County cty 
    on c.FilingCounty_id = cty.Id
  left join CaseFee cf
    on c.Id = cf.Case_id
where cty.Name in ('Reeves', 'Ward')
  and c.CaseStatus = 'presuit'		
  and cf.Type is not null
  and cf.Type != 'titleresearchfee'

-- There are two fees that are not Title Research Fees, but the have a description
-- that indicates they are, in fact, Title Research Fees and the fee amounts zero.
-- so they are pretty much irrelevant.

select c.ControlNumber, c.SuitType, c.CauseNumber,
       IsNull(cf.Type,'') "Case Fee Type",
	   IsNull(cf.Description, '') "Case Fee Description", IsNull(cf.Amount, 0) FeeAmount,
	   case when cf.Id is null then 0 else 1 end FeeRecords
from [Case] c
  join County cty 
	on c.FilingCounty_id = cty.Id
  left join CaseFee cf
	on c.Id = cf.Case_id
where cty.Name in ('Reeves', 'Ward')
  and c.CaseStatus = 'presuit'		
  and cf.Type is null
  and cf.Case_id is not null

  -- There are no Case Fees in Reeves or Ward Counties with CaseFee.Type of null.


select c.ControlNumber, c.SuitType, c.CauseNumber, c.PlaintiffStyling
from [Case] c
  join County cty 
    on c.FilingCounty_id = cty.Id
where cty.Name in ('Reeves', 'Ward')
  and c.SuitType = 'suit'
  and c.CaseStatus = 'presuit'

-- 1,520 presuit cases to be filed in Reeves or Ward Counties

-- drop table #FeeInfo

select x.CaseId, x.ControlNumber, x.SuitType, x.CauseNumber, x.CaseLink,
       y.Fees, y.NumberOfFeeRecords,
       z.Tracts, z.TractPropertyAccounts
into #FeeInfo
from ( select c.Id CaseId, c.ControlNumber, c.SuitType, c.CauseNumber, 'http://impact/#/suitCase/' + c.ControlNumber CaseLink
		from [Case] c
		  join County cty 
			on c.FilingCounty_id = cty.Id
		where cty.Name in ('Reeves', 'Ward')
		  and c.SuitType = 'suit'
		  and c.CaseStatus = 'presuit'
     ) x
  join ( select CaseId, sum(FeeAmount) Fees, sum(FeeRecords) NumberOfFeeRecords
			from ( select c.Id CaseId, 
						   IsNull(cf.Type,'') "Case Fee Type",
						   IsNull(cf.Description, '') "Case Fee Description", IsNull(cf.Amount, 0) FeeAmount,
						   case when cf.Id is null then 0 else 1 end FeeRecords
					from [Case] c
					  join County cty 
						on c.FilingCounty_id = cty.Id
					  left join CaseFee cf
						on c.Id = cf.Case_id
					where cty.Name in ('Reeves', 'Ward')
					  and c.CaseStatus = 'presuit'
					  and c.SuitType = 'suit'
					  and ( cf.Type is null or cf.Type in ('titleresearchfee', 'other') )
                  ) a
			group by CaseId
		) y
    on x.CaseId = y.CaseId
  join ( select CaseId, sum(Tract) Tracts, sum(TractPropertyAccounts) TractPropertyAccounts
			from ( select CaseId, 
						  case when TractId is null then 0 else 1 end Tract,
						  sum(TractPropertyAccount) TractPropertyAccounts
				   from ( select c.Id CaseId, c.ControlNumber, c.SuitType, c.CauseNumber, 
								 t.Id TractId, 
								 case when tpa.Tract_id is null then 0 else 1 end TractPropertyAccount
						  from [Case] c
							join County cty 
							  on c.FilingCounty_id = cty.Id
							left join Tract t
							  on c.Id = t.Case_id
							left join TractPropertyAccount tpa
							  on t.Id = tpa.Tract_id
						  where cty.Name in ('Reeves', 'Ward')
							and c.CaseStatus = 'presuit'
							and c.SuitType = 'suit'
						 ) a
				   group by CaseId, TractId
				  ) b
			group by CaseId
	 ) z
  on x.CaseId = z.CaseId

-- 1520 records

-- drop table #FeeInfoWithStats

select *, case when Tracts > 0 then 1 else 0 end HasAtLeastOneTract,
       case when Tracts > 2 then Tracts - 2 else 0 end NumberOfTractsMoreThanTwo,
	   0 NewTitleResearchFee
into #FeeInfoWithStats
from #FeeInfo

update #FeeInfoWithStats
set NewTitleResearchFee = (HasAtLeastOneTract * 300) + (NumberOfTractsMoreThanTwo * 150)


-- Are there any presuits with more than one Case Fee record

select *
from #FeeInfoWithStats
where NumberOfFeeRecords > 1

-- No. Good! We can assume zero or one Case Fee record per Case.

select *
from #FeeInfoWithStats
order by SuitType, NewTitleResearchFee desc, Tracts desc, Fees

-- 1520, put these results in a spreadsheet to show before and after the change.

select count(*)
from #FeeInfoWithStats
where Fees != NewTitleResearchFee

-- 1365

select *
from #FeeInfoWithStats
where Fees != NewTitleResearchFee
  and NumberOfFeeRecords = 1

-- 1347 case fee records to be updated

select *
from #FeeInfoWithStats
where Fees != NewTitleResearchFee
  and NumberOfFeeRecords = 0

-- 18 cases that need new cae fee records added.


select *
from #FeeInfoWithStats
where Fees != NewTitleResearchFee
  and NumberOfFeeRecords != 0
  and HasAtLeastOneTract = 1
  and NumberOfTractsMoreThanTwo > 0

-- 501


select *
from #FeeInfoWithStats
where Tracts between 1 and 2
  and Fees != NewTitleResearchFee
  and NumberOfFeeRecords = 1

-- 846

update cf
set cf.Amount = fi.NewTitleResearchFee
from CaseFee cf
  join #FeeInfoWithStats fi
    on cf.Case_id = fi.CaseId
where fi.Tracts between 1 and 2
  and fi.Fees != fi.NewTitleResearchFee
  and fi.NumberOfFeeRecords = 1

update c
set Hash = 0
from [Case] c
  join #FeeInfoWithStats fi
    on c.Id = fi.CaseId
where fi.Tracts between 1 and 2
  and fi.Fees != fi.NewTitleResearchFee
  and fi.NumberOfFeeRecords = 1


select *
from #FeeInfoWithStats
where Tracts between 1 and 2
  and NumberOfFeeRecords = 0

-- 11

select min(id)
from CaseFee

-- 33034, need to insert the new case fee records with ids before 33034


insert into CaseFee
( id, DisplayOrderNumber, Description, Payee, Paid, Type, Amount, Case_id)
select 32900 + row_number() over (order by CaseId) as id,
       1 DisplayOrderNumber, 'Title Research Fee' Description,
       'McCreary Veselka Bragg & Allen, P.C.' Payee, 0 Paid, 'titleresearchfee' Type,
	   NewTitleResearchFee Amount, CaseId Case_id
from #FeeInfoWithStats
where Tracts between 1 and 2
  and NumberOfFeeRecords = 0


update c 
set Hash = 0
from [Case] c
  join #FeeInfoWithStats fi
    on c.Id = fi.CaseId
where fi.Tracts between 1 and 2
  and fi.NumberOfFeeRecords = 0  


select *
from #FeeInfoWithStats
where Tracts between 3 and 10
  and Fees != NewTitleResearchFee

-- 400

select *
from #FeeInfoWithStats
where Tracts between 3 and 10
  and NumberOfFeeRecords = 1
  and Fees != NewTitleResearchFee

-- 396

update cf
set cf.Amount = NewTitleResearchFee
from CaseFee cf
  join #FeeInfoWithStats fi
    on cf.Case_id = fi.CaseId
where fi.Tracts between 3 and 10
  and fi.NumberOfFeeRecords = 1
  and fi.Fees != NewTitleResearchFee


update c
set Hash = 0
from [Case] c
  join #FeeInfoWithStats fi
    on c.Id = fi.CaseId
where fi.Tracts between 3 and 10
  and fi.NumberOfFeeRecords = 1
  and fi.Fees != NewTitleResearchFee


select *
from #FeeInfoWithStats
where Tracts between 3 and 10
  and NumberOfFeeRecords = 0
  and Fees != NewTitleResearchFee

-- 4

insert into CaseFee
( id, DisplayOrderNumber, Description, Payee, Paid, Type, Amount, Case_id)
select 32920 + row_number() over (order by CaseId) as id,
       1 DisplayOrderNumber, 'Title Research Fee' Description,
       'McCreary Veselka Bragg & Allen, P.C.' Payee, 0 Paid, 'titleresearchfee' Type,
	   NewTitleResearchFee Amount, CaseId Case_id
from #FeeInfoWithStats
where Tracts between 3 and 10
  and NumberOfFeeRecords = 0

-- 4 rows

update c
set Hash = 0
from [Case] c
  join #FeeInfoWithStats fi
    on c.Id = fi.CaseId
where fi.Tracts between 3 and 10
  and fi.NumberOfFeeRecords = 0


select *
from #FeeInfoWithStats
where Tracts > 10
  and Fees != NewTitleResearchFee
  and Fees != 300

-- 105 presuits

select *
from #FeeInfoWithStats
where Tracts > 10
  and NumberOfFeeRecords = 1
  and Fees != NewTitleResearchFee
  and Fees != 300

-- 102

update cf
set cf.Amount = 300
from CaseFee cf
  join #FeeInfoWithStats fi
    on cf.Case_id = fi.CaseId
where fi.Tracts > 10
  and fi.NumberOfFeeRecords = 1
  and fi.Fees != fi.NewTitleResearchFee
  and Fees != 300

update c
set Hash = 0
from [Case] c
  join #FeeInfoWithStats fi
    on c.Id = fi.CaseId
where fi.Tracts > 10
  and fi.NumberOfFeeRecords = 1
  and fi.Fees != fi.NewTitleResearchFee
  and Fees != 300


select *
from #FeeInfoWithStats
where Tracts > 10
  and NumberOfFeeRecords = 0
  and Fees != NewTitleResearchFee

-- 3

insert into CaseFee
( id, DisplayOrderNumber, Description, Payee, Paid, Type, Amount, Case_id)
select 32930 + row_number() over (order by CaseId) as id,
       1 DisplayOrderNumber, 'Title Research Fee' Description,
       'McCreary Veselka Bragg & Allen, P.C.' Payee, 0 Paid, 'titleresearchfee' Type,
	   NewTitleResearchFee Amount, CaseId Case_id
from #FeeInfoWithStats
where Tracts > 10
  and NumberOfFeeRecords = 0
  and Fees != NewTitleResearchFee
  order by Case_id

update c
set Hash = 0
from [Case] c
  join #FeeInfoWithStats fi
    on c.Id = fi.CaseId
where Tracts > 10
  and NumberOfFeeRecords = 0
  and Fees != NewTitleResearchFee


select *
from #FeeInfoWithStats
where Tracts > 10
  and Fees != 300

select count(*)
from [Case]
where Hash = 0