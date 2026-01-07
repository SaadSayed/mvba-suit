
-- Eastland County TractPropertyAccounts in the same Case,
-- but not the same Tract as an Eastland CAD TractPropertyAccount

select cty.*, cad.*
from ( select distinct c.ControlNumber, t.Id Tract_id, tpa.AccountNumber PropertyAccountNumber
		from [Case] c
		  join Tract t
			on c.Id = t.Case_id
		  join TractPropertyAccount tpa
			on t.Id = tpa.Tract_id
		  join Jurisdiction j
			on tpa.Jurisdiction_id = j.Id
		where j.JurisdictionCode = 'L067'
	) cty
join ( select distinct c.ControlNumber, t.Id Tract_id, tpa.AccountNumber PropertyAccountNumber
		from [Case] c
		  join Tract t
			on c.Id = t.Case_id
		  join TractPropertyAccount tpa
			on t.Id = tpa.Tract_id
		  join Jurisdiction j
			on tpa.Jurisdiction_id = j.Id
		where j.JurisdictionCode = 'L067AD'
	) cad
  on cty.ControlNumber = cad.ControlNumber
  and cty.Tract_id != cad.Tract_id
  and cty.PropertyAccountNumber = cad.PropertyAccountNumber


-- None


-- Eastland County TractPropertyAccounts in the same Tract as an Eastland CAD TractPropertyAccount
-- The accounts are considered a match if they have the same account number.

select cty.TractPropertyAccount_id
from ( select distinct tpa.Tract_id, tpa.Id TractPropertyAccount_id, tpa.AccountNumber PropertyAccountNumber
       from TractPropertyAccount tpa
		  join Jurisdiction j
			on tpa.Jurisdiction_id = j.Id
		where j.JurisdictionCode = 'L067'
	) cty
 join ( select distinct tpa.Tract_id, tpa.Id, tpa.AccountNumber PropertyAccountNumber
		from TractPropertyAccount tpa
		  join Jurisdiction j
			on tpa.Jurisdiction_id = j.Id
		where j.JurisdictionCode = 'L067AD'
	) cad
  on cty.Tract_id = cad.Tract_id
  and cty.PropertyAccountNumber = cad.PropertyAccountNumber 

  -- 1,368 Eastland County TractPropertyAccounts

update ttr
  set Subjurisdiction_id = ( select s.Id
						     from Subjurisdiction s join Jurisdiction j on s.Jurisdiction_id = j.Id
                             where j.JurisdictionCode = 'L067'
							   and s.SubjurisdictionCode = 'BPP'
						   )
from TractTaxRecord ttr
  join Subjurisdiction s
    on ttr.Subjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where s.SubjurisdictionCode = 'BP4'
  and j.JurisdictionCode = 'L067'

-- 3


select COUNT(*)
from TractTaxRecord ttr
where ttr.TractPropertyAccount_id in (	select cty.TractPropertyAccount_id
									from ( select distinct tpa.Tract_id, tpa.Id TractPropertyAccount_id, tpa.AccountNumber PropertyAccountNumber
										   from TractPropertyAccount tpa
											  join Jurisdiction j
												on tpa.Jurisdiction_id = j.Id
											where j.JurisdictionCode = 'L067'
										) cty
									 join ( select distinct tpa.Tract_id, tpa.Id, tpa.AccountNumber PropertyAccountNumber
											from TractPropertyAccount tpa
											  join Jurisdiction j
												on tpa.Jurisdiction_id = j.Id
											where j.JurisdictionCode = 'L067AD'
										) cad
									  on cty.Tract_id = cad.Tract_id
									  and cty.PropertyAccountNumber = cad.PropertyAccountNumber 
								)

-- 8048

select ttr.Id, t.Id Tract_id, oldtpa.Id OldTractPropertyAccount_Id, newtpa.Id NewTractPropertyAccount_Id,
       oldsubj.Id OldSubjurisdictionId, oldsubj.SubjurisdictionCode OldSubjCode, oldsubj.ContractSortName OldSubjName, 
	   newsubj.Id NewSubjurisdictionId, newsubj.SubjurisdictionCode NewSubjCode, newsubj.ContractSortName NewSubjName
from TractTaxRecord ttr
 join Subjurisdiction oldsubj
   on ttr.Subjurisdiction_id = oldsubj.Id
 join Subjurisdiction newsubj
   on oldsubj.SubjurisdictionCode = newsubj.SubjurisdictionCode
   and newsubj.Jurisdiction_id = ( select Id from Jurisdiction where JurisdictionCode = 'L067AD' )
 join TractPropertyAccount oldtpa
   on ttr.TractPropertyAccount_id = oldtpa.Id
  join Tract t 
    on oldtpa.Tract_id = t.Id
  join TractPropertyAccount newtpa
    on t.Id = newtpa.Tract_id
	and newtpa.Jurisdiction_id = ( select Id from Jurisdiction where JurisdictionCode = 'L067AD' )
	and newtpa.AccountNumber = oldtpa.AccountNumber
where ttr.TractPropertyAccount_id in (	select cty.TractPropertyAccount_id
									from ( select distinct tpa.Tract_id, tpa.Id TractPropertyAccount_id, tpa.AccountNumber PropertyAccountNumber
										   from TractPropertyAccount tpa
											  join Jurisdiction j
												on tpa.Jurisdiction_id = j.Id
											where j.JurisdictionCode = 'L067'
										) cty
									 join ( select distinct tpa.Tract_id, tpa.Id, tpa.AccountNumber PropertyAccountNumber
											from TractPropertyAccount tpa
											  join Jurisdiction j
												on tpa.Jurisdiction_id = j.Id
											where j.JurisdictionCode = 'L067AD'
										) cad
									  on cty.Tract_id = cad.Tract_id
									  and cty.PropertyAccountNumber = cad.PropertyAccountNumber 
								)


update ttr
  set TractPropertyAccount_id = newtpa.Id,
      Subjurisdiction_id = newsubj.Id
from TractTaxRecord ttr
 join Subjurisdiction oldsubj
   on ttr.Subjurisdiction_id = oldsubj.Id
 join Subjurisdiction newsubj
   on oldsubj.SubjurisdictionCode = newsubj.SubjurisdictionCode
   and newsubj.Jurisdiction_id = ( select Id from Jurisdiction where JurisdictionCode = 'L067AD' )
 join TractPropertyAccount oldtpa
   on ttr.TractPropertyAccount_id = oldtpa.Id
  join Tract t 
    on oldtpa.Tract_id = t.Id
  join TractPropertyAccount newtpa
    on t.Id = newtpa.Tract_id
	and newtpa.Jurisdiction_id = ( select Id from Jurisdiction where JurisdictionCode = 'L067AD' )
	and newtpa.AccountNumber = oldtpa.AccountNumber
where ttr.TractPropertyAccount_id in (	select cty.TractPropertyAccount_id
									from ( select distinct tpa.Tract_id, tpa.Id TractPropertyAccount_id, tpa.AccountNumber PropertyAccountNumber
										   from TractPropertyAccount tpa
											  join Jurisdiction j
												on tpa.Jurisdiction_id = j.Id
											where j.JurisdictionCode = 'L067'
										) cty
									 join ( select distinct tpa.Tract_id, tpa.Id, tpa.AccountNumber PropertyAccountNumber
											from TractPropertyAccount tpa
											  join Jurisdiction j
												on tpa.Jurisdiction_id = j.Id
											where j.JurisdictionCode = 'L067AD'
										) cad
									  on cty.Tract_id = cad.Tract_id
									  and cty.PropertyAccountNumber = cad.PropertyAccountNumber 
								)



select COUNT(*)
from JudgmentTaxRecord jtr
where jtr.TractPropertyAccount_id in (	select cty.TractPropertyAccount_id
									from ( select distinct tpa.Tract_id, tpa.Id TractPropertyAccount_id, tpa.AccountNumber PropertyAccountNumber
										   from TractPropertyAccount tpa
											  join Jurisdiction j
												on tpa.Jurisdiction_id = j.Id
											where j.JurisdictionCode = 'L067'
										) cty
									 join ( select distinct tpa.Tract_id, tpa.Id, tpa.AccountNumber PropertyAccountNumber
											from TractPropertyAccount tpa
											  join Jurisdiction j
												on tpa.Jurisdiction_id = j.Id
											where j.JurisdictionCode = 'L067AD'
										) cad
									  on cty.Tract_id = cad.Tract_id
									  and cty.PropertyAccountNumber = cad.PropertyAccountNumber 
								)

-- 4,523

select jtr.Id, t.Id Tract_id, oldtpa.Id OldTractPropertyAccount_Id, newtpa.Id NewTractPropertyAccount_Id,
       oldsubj.Id OldSubjurisdictionId, oldsubj.SubjurisdictionCode OldSubjCode, oldsubj.ContractSortName OldSubjName, 
	   newsubj.Id NewSubjurisdictionId, newsubj.SubjurisdictionCode NewSubjCode, newsubj.ContractSortName NewSubjName
from JudgmentTaxRecord jtr
 join Subjurisdiction oldsubj
   on jtr.Subjurisdiction_id = oldsubj.Id
 join Subjurisdiction newsubj
   on oldsubj.SubjurisdictionCode = newsubj.SubjurisdictionCode
   and newsubj.Jurisdiction_id = ( select Id from Jurisdiction where JurisdictionCode = 'L067AD' )
 join TractPropertyAccount oldtpa
   on jtr.TractPropertyAccount_id = oldtpa.Id
  join Tract t 
    on oldtpa.Tract_id = t.Id
  join TractPropertyAccount newtpa
    on t.Id = newtpa.Tract_id
	and newtpa.Jurisdiction_id = ( select Id from Jurisdiction where JurisdictionCode = 'L067AD' )
	and newtpa.AccountNumber = oldtpa.AccountNumber
where jtr.TractPropertyAccount_id in (	select cty.TractPropertyAccount_id
									from ( select distinct tpa.Tract_id, tpa.Id TractPropertyAccount_id, tpa.AccountNumber PropertyAccountNumber
										   from TractPropertyAccount tpa
											  join Jurisdiction j
												on tpa.Jurisdiction_id = j.Id
											where j.JurisdictionCode = 'L067'
										) cty
									 join ( select distinct tpa.Tract_id, tpa.Id, tpa.AccountNumber PropertyAccountNumber
											from TractPropertyAccount tpa
											  join Jurisdiction j
												on tpa.Jurisdiction_id = j.Id
											where j.JurisdictionCode = 'L067AD'
										) cad
									  on cty.Tract_id = cad.Tract_id
									  and cty.PropertyAccountNumber = cad.PropertyAccountNumber 
								)


update jtr
  set TractPropertyAccount_id = newtpa.Id,
      Subjurisdiction_id = newsubj.Id
from JudgmentTaxRecord jtr
 join Subjurisdiction oldsubj
   on jtr.Subjurisdiction_id = oldsubj.Id
 join Subjurisdiction newsubj
   on oldsubj.SubjurisdictionCode = newsubj.SubjurisdictionCode
   and newsubj.Jurisdiction_id = ( select Id from Jurisdiction where JurisdictionCode = 'L067AD' )
 join TractPropertyAccount oldtpa
   on jtr.TractPropertyAccount_id = oldtpa.Id
  join Tract t 
    on oldtpa.Tract_id = t.Id
  join TractPropertyAccount newtpa
    on t.Id = newtpa.Tract_id
	and newtpa.Jurisdiction_id = ( select Id from Jurisdiction where JurisdictionCode = 'L067AD' )
	and newtpa.AccountNumber = oldtpa.AccountNumber
where jtr.TractPropertyAccount_id in (	select cty.TractPropertyAccount_id
									from ( select distinct tpa.Tract_id, tpa.Id TractPropertyAccount_id, tpa.AccountNumber PropertyAccountNumber
										   from TractPropertyAccount tpa
											  join Jurisdiction j
												on tpa.Jurisdiction_id = j.Id
											where j.JurisdictionCode = 'L067'
										) cty
									 join ( select distinct tpa.Tract_id, tpa.Id, tpa.AccountNumber PropertyAccountNumber
											from TractPropertyAccount tpa
											  join Jurisdiction j
												on tpa.Jurisdiction_id = j.Id
											where j.JurisdictionCode = 'L067AD'
										) cad
									  on cty.Tract_id = cad.Tract_id
									  and cty.PropertyAccountNumber = cad.PropertyAccountNumber 
								)



delete
from TractPropertyAccount
where Id in ( select cty.TractPropertyAccount_id
			  from ( select distinct tpa.Tract_id, tpa.Id TractPropertyAccount_id, tpa.AccountNumber PropertyAccountNumber
				     from TractPropertyAccount tpa
					   join Jurisdiction j
						 on tpa.Jurisdiction_id = j.Id
				     where j.JurisdictionCode = 'L067'
				   ) cty
				join ( select distinct tpa.Tract_id, tpa.Id, tpa.AccountNumber PropertyAccountNumber
				       from TractPropertyAccount tpa
						 join Jurisdiction j
						   on tpa.Jurisdiction_id = j.Id
					   where j.JurisdictionCode = 'L067AD'
					 ) cad
				  on cty.Tract_id = cad.Tract_id
					and cty.PropertyAccountNumber = cad.PropertyAccountNumber 
			)

-- 1368



select cty.TractPropertyAccount_id
from ( select distinct tpa.Tract_id, tpa.Id TractPropertyAccount_id, tpa.AccountNumber PropertyAccountNumber
	   from TractPropertyAccount tpa
	     join Jurisdiction j
		   on tpa.Jurisdiction_id = j.Id
	   where j.JurisdictionCode = 'L067'
	 ) cty
  left join ( select distinct tpa.Tract_id, tpa.Id, tpa.AccountNumber PropertyAccountNumber
			  from TractPropertyAccount tpa
			    join Jurisdiction j
				  on tpa.Jurisdiction_id = j.Id
			  where j.JurisdictionCode = 'L067AD'
			) cad
    on cty.Tract_id = cad.Tract_id
    and cty.PropertyAccountNumber = cad.PropertyAccountNumber 
where cad.Tract_id is null

-- 442



select Id, EnterpriseId, AccountNumber, GeoNumber, AssessedName, Jurisdiction_id OldJurisdictionId,
       ( select Id from Jurisdiction where JurisdictionCode = 'L067AD') NewJurisdictionId,
	   EnterprisePropertyAccountId, 
	   'L067AD' + SUBSTRING(EnterprisePropertyAccountId, 5, len(EnterprisePropertyAccountId)) NewEnterprisePropertyAccountId
from TractPropertyAccount 
where Id in (select cty.TractPropertyAccount_id
				from ( select distinct tpa.Tract_id, tpa.Id TractPropertyAccount_id, tpa.AccountNumber PropertyAccountNumber
					   from TractPropertyAccount tpa
						  join Jurisdiction j
							on tpa.Jurisdiction_id = j.Id
						where j.JurisdictionCode = 'L067'
					) cty
				 left join ( select distinct tpa.Tract_id, tpa.Id, tpa.AccountNumber PropertyAccountNumber
							 from TractPropertyAccount tpa
							   join Jurisdiction j
								 on tpa.Jurisdiction_id = j.Id
							 where j.JurisdictionCode = 'L067AD'
							) cad
				  on cty.Tract_id = cad.Tract_id
				  and cty.PropertyAccountNumber = cad.PropertyAccountNumber 
				where cad.Tract_id is null
			)

-- 442

update tpa
  set EnterpriseId = null,
      Jurisdiction_id = (select Id from Jurisdiction where JurisdictionCode = 'L067AD'),
	  EnterprisePropertyAccountId = 'L067AD' + substring(EnterprisePropertyAccountId, 5, len(EnterprisePropertyAccountId))
from TractPropertyAccount tpa
where Id in ( select cty.TractPropertyAccount_id
				from ( select distinct tpa.Tract_id, tpa.Id TractPropertyAccount_id, tpa.AccountNumber PropertyAccountNumber
					   from TractPropertyAccount tpa
						  join Jurisdiction j
							on tpa.Jurisdiction_id = j.Id
						where j.JurisdictionCode = 'L067'
					) cty
				 left join ( select distinct tpa.Tract_id, tpa.Id, tpa.AccountNumber PropertyAccountNumber
							 from TractPropertyAccount tpa
							   join Jurisdiction j
								 on tpa.Jurisdiction_id = j.Id
							 where j.JurisdictionCode = 'L067AD'
							) cad
				  on cty.Tract_id = cad.Tract_id
				  and cty.PropertyAccountNumber = cad.PropertyAccountNumber 
				where cad.Tract_id is null
			)

-- 442


select distinct tpa.Tract_id, tpa.Id TractPropertyAccount_id, tpa.AccountNumber PropertyAccountNumber
from TractPropertyAccount tpa
  join Jurisdiction j
	on tpa.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L067'


-- None.


-- Plaintiffs


select COUNT(*)
from Party p
  join Subjurisdiction s
	on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
	on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L067'

-- 1138

select COUNT(*)
from (select distinct Case_id
		from Party p
		  join Subjurisdiction s
			on p.ClientSubjurisdiction_id = s.Id
		  join Jurisdiction j
			on s.Jurisdiction_id = j.Id
		where j.JurisdictionCode = 'L067'
	) cty
  join (select distinct Case_id
		from Party p
		  join Subjurisdiction s
			on p.ClientSubjurisdiction_id = s.Id
		  join Jurisdiction j
			on s.Jurisdiction_id = j.Id
		where j.JurisdictionCode = 'L067AD'
	) cad
  on cty.Case_id = cad.Case_id

-- 965


select COUNT(*)
from (select distinct Case_id
		from Party p
		  join Subjurisdiction s
			on p.ClientSubjurisdiction_id = s.Id
		  join Jurisdiction j
			on s.Jurisdiction_id = j.Id
		where j.JurisdictionCode = 'L067'
	) cty
  left join (select distinct Case_id
		from Party p
		  join Subjurisdiction s
			on p.ClientSubjurisdiction_id = s.Id
		  join Jurisdiction j
			on s.Jurisdiction_id = j.Id
		where j.JurisdictionCode = 'L067AD'
	) cad
  on cty.Case_id = cad.Case_id
where cad.Case_id is null

-- 164

select COUNT(*)
from (select distinct Case_id
		from Party p
		  join Subjurisdiction s
			on p.ClientSubjurisdiction_id = s.Id
		  join Jurisdiction j
			on s.Jurisdiction_id = j.Id
		where j.JurisdictionCode = 'L067'
	) cty
  right join (select distinct Case_id
		from Party p
		  join Subjurisdiction s
			on p.ClientSubjurisdiction_id = s.Id
		  join Jurisdiction j
			on s.Jurisdiction_id = j.Id
		where j.JurisdictionCode = 'L067AD'
	) cad
  on cty.Case_id = cad.Case_id
where cty.Case_id is null

-- 108



select p.Case_id, j.JurisdictionCode, j.ContractSortName, s.SubjurisdictionCode, s.ContractSortName SubjurisdictionName, p.*
from Party p
  join Subjurisdiction s 
    on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L067'
  and s.SubjurisdictionCode = 'BP4'

-- 2

update p
  set ClientSubjurisdiction_id = ( select s.Id
									 from Subjurisdiction s join Jurisdiction j on s.Jurisdiction_id = j.Id
									 where j.JurisdictionCode = 'L067'
									   and s.SubjurisdictionCode = 'BPP'
								   )
from Party p
  join Subjurisdiction s 
    on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L067'
  and s.SubjurisdictionCode = 'BP4'


select p.Id, p.Name, p.ClientSubjurisdiction_id, oldSubj.SubjurisdictionCode, oldSubj.ContractSortName OldSubjurisdictionName, newSubj.Id, newSubj.SubjurisdictionCode, newSubj.ContractSortName NewSubjurisdictionName
from Party p
  join Subjurisdiction oldsubj
	on p.ClientSubjurisdiction_id = oldsubj.Id
  join Jurisdiction j
	on oldSubj.Jurisdiction_id = j.Id
  left join Subjurisdiction newSubj
    on oldsubj.SubjurisdictionCode = newSubj.SubjurisdictionCode
	and newSubj.Jurisdiction_id = ( select Id from Jurisdiction where JurisdictionCode = 'L067AD')
where j.JurisdictionCode = 'L067'

-- 1138


update p
  set ClientSubjurisdiction_id = newSubj.Id
from Party p
  join Subjurisdiction oldsubj
	on p.ClientSubjurisdiction_id = oldsubj.Id
  join Jurisdiction j
	on oldSubj.Jurisdiction_id = j.Id
  left join Subjurisdiction newSubj
    on oldsubj.SubjurisdictionCode = newSubj.SubjurisdictionCode
	and newSubj.Jurisdiction_id = ( select Id from Jurisdiction where JurisdictionCode = 'L067AD')
where j.JurisdictionCode = 'L067'

-- 1138

select COUNT(*)
from Party p
  join Subjurisdiction s
	on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
	on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L067'

-- 0

select j.JurisdictionCode, j.ContractSortName JurisdictionName, S.SubjurisdictionCode, s.ContractSortName SubjurisdictionName, p.*
from Party p
  join Subjurisdiction s
    on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
	on s.Jurisdiction_id = j.Id
where Case_id in (
					select p.Case_id
					from Party p
					  join Subjurisdiction s
						on p.ClientSubjurisdiction_id = s.Id
					  join Jurisdiction j
						on s.Jurisdiction_id = j.Id
					where j.JurisdictionCode = 'L067AD'
					group by p.Case_Id
				)
  and j.JurisdictionCode != 'L067AD'

-- 163 non-Eastland CAD parties in suits with Eastland CAD parties.


-- Are DisplayOrderNumbers unique for Eastland CAD Parties?

select p.Case_id, p.DisplayOrderNumber, COUNT(*) parties
from Party p
  join Subjurisdiction s
	on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L067AD'
group by p.Case_id, p.DisplayOrderNumber
having COUNT(*) > 1

-- None. Yay!


-- Do we intervene in any of our own suits for Eastland CAD?

select 'http://impact/Case/Details/' + cast(Case_id as varchar), COUNT(*) PartyTypes
from ( select p.Case_id, p.PartyType, COUNT(*) parties
	   from Party p
	     join Subjurisdiction s
		   on p.ClientSubjurisdiction_id = s.Id
		 join Jurisdiction j
 		   on s.Jurisdiction_id = j.Id
	   where j.JurisdictionCode = 'L067AD'
	   group by p.Case_id, p.PartyType
	  ) a
group by Case_id 
having COUNT(*) > 1

-- Yes, for 15 suits.

/*

http://impact/Case/Details/13258263	2
http://impact/Case/Details/14203211	2
http://impact/Case/Details/26608583	2
http://impact/Case/Details/26608584	2
http://impact/Case/Details/26608585	2
http://impact/Case/Details/26608586	2
http://impact/Case/Details/26608587	2
http://impact/Case/Details/26608590	2
http://impact/Case/Details/26608593	2
http://impact/Case/Details/26608595	2
http://impact/Case/Details/26608598	2
http://impact/Case/Details/37690686	2
http://impact/Case/Details/49281233	2
http://impact/Case/Details/76556480	2
http://impact/Case/Details/90803738	2
*/

select COUNT(*)
from Party 
where Id in ( select p.Id
             from Party p
			   join Subjurisdiction s
			     on p.ClientSubjurisdiction_id = s.Id
			   join Jurisdiction j
			     on s.Jurisdiction_id = j.Id
		     where j.JurisdictionCode = 'L067AD'
	       )

-- 3209

select *
from Party 
where Id in ( select p.Id
             from Party p
			   join Subjurisdiction s
			     on p.ClientSubjurisdiction_id = s.Id
			   join Jurisdiction j
			     on s.Jurisdiction_id = j.Id
		     where j.JurisdictionCode = 'L067AD'
	       )
  and AttachedServiceParty = 1
  and EFileTexasGuid is null

select *
from Party 
where Id in ( select p.Id
             from Party p
			   join Subjurisdiction s
			     on p.ClientSubjurisdiction_id = s.Id
			   join Jurisdiction j
			     on s.Jurisdiction_id = j.Id
		     where j.JurisdictionCode = 'L067AD'
	       )
  and ( ClientType != 'mvbaclient'
     or ExternalAttorneyName is not null
     or ExternalAttorneyBarNumber is not null
	 or ExternalAttorneyFirmName is not null
	 or ExternalAttorneyCareOf is not null
	 or ExternalAttorneyStreet is not null
	 or ExternalAttorneyCity is not null
	 or ExternalAttorneyState is not null
	 or ExternalAttorneyZipCode is not null
	 or ExternalAttorneyZipPlus is not null
     or ExternalAttorneyEmailAddress is not null
	 or ExternalAttorneyPhoneNumber is not null
	 or ExternalAttorneyPhoneExtension is not null
	 or ExternalAttorneyFaxNumber is not null
	 or ExternalAttorneyFaxExtension is not null
	 or ExternalAttorneyEFileTexasServiceContactGuid is not null
	 or ExternalAttorneyEFileTexasServiceContactEmail is not null
	 or ExternalAttorneyEFileTexasServiceContactLastUpdated is not null
     or CoPlaintiff_Id is not null
	)

-- None

-- drop table #replacedParty

select p.Id, p.Case_id, p.PartyType, p.DisplayOrderNumber, p.InActive
into #replacedParty
from Party p
  join ( select p.Case_id, p.PartyType, min(p.DisplayOrderNumber) FirstDisplayOrderNumber
		 from Party p
	       join Subjurisdiction s
		     on p.ClientSubjurisdiction_id = s.Id
		   join Jurisdiction j
		     on s.Jurisdiction_id = j.Id
		 where j.JurisdictionCode = 'L067AD'
		 group by p.Case_id, p.PartyType
	   ) a
  on p.Case_id = a.Case_id
  and p.PartyType = a.PartyType
  and p.DisplayOrderNumber = a.FirstDisplayOrderNumber

-- 1252

select a.Case_id, a.PartyType, s.Id ClientSubjuridiction_id
into #newClientSubjuridictionId
from ( select p.Case_id, p.PartyType, min(s.DisplayOrderNumber) FirstSubjDisplayOrderNumber
       from Party p
	     join Subjurisdiction s
		   on p.ClientSubjurisdiction_id = s.Id
		 join Jurisdiction j
		   on s.Jurisdiction_id = j.Id
	   where j.JurisdictionCode = 'L067AD'
	   group by p.Case_id, p.PartyType
	  ) a
  join Subjurisdiction s
    on s.Jurisdiction_id = ( select Id from Jurisdiction where JurisdictionCode = 'L067AD' )
    and a.FirstSubjDisplayOrderNumber = s.DisplayOrderNumber

-- 1252

select COUNT(*)
from Party p
  join Subjurisdiction s
	on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L067AD'

-- 3209

delete p
from Party p
  join Subjurisdiction s
	on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L067AD'

-- 3209

insert into Party 
( Id, Name, ClientType, DisplayOrderNumber, InActive, PartyType, Case_id, ClientSubjurisdiction_id, AttachedServiceParty )
select r.Id, 'Eastland County Appraisal District' Name, 'mvbaclient' ClientType,
       r.DisplayOrderNumber, r.InActive, r.PartyType, r.Case_id, n.ClientSubjuridiction_id,
       0 AttachedServiceParty
from #replacedParty r
  join #newClientSubjuridictionId n
    on r.Case_id = n.Case_id
	and r.PartyType = n.PartyType

-- 1252

select j.JurisdictionCode, s.SubjurisdictionCode, s.ContractSortName, s.DisplayOrderNumber, COUNT(*)
from Party p
  join Subjurisdiction s
	on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
	on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L067AD'
group by j.JurisdictionCode, s.SubjurisdictionCode, s.ContractSortName, s.DisplayOrderNumber
order by s.DisplayOrderNumber


/*

JurisdictionCode	SubjurisdictionCode	ContractSortName	DisplayOrderNumber	(No column name)
L067AD	000	Eastland County	1	1122
L067AD	102	Rising Star, City of	3	3
L067AD	103	Cisco, City of	4	26
L067AD	104	Eastland, City of	5	23
L067AD	106	Ranger, City of	6	12
L067AD	902	Cisco I. S. D.	7	6
L067AD	903	Eastland I. S. D.	8	22
L067AD	907	Ranger I. S. D.	9	24
L067AD	908	Rising Star I. S. D.	10	12
L067AD	203	Cisco College District	15	2

*/


-- Display Order Issues. We decided that was okay:

select Case_id, MIN(DisplayOrderNumber) FirstDisplayOrderNumber, MAX(DisplayOrderNumber) LastDisplayOrderNumber, 
       COUNT(*) parties
from Party 
where Case_id in ( select distinct Case_id
                   from Party p
				     join Subjurisdiction s
					   on p.ClientSubjurisdiction_id = s.Id
					 join Jurisdiction j
					   on s.Jurisdiction_id = j.Id
				   where j.JurisdictionCode = 'L067AD'
				  ) 
group by Case_id
having MIN(DisplayOrderNumber) != 1

-- 2


select Case_id, MIN(DisplayOrderNumber) FirstDisplayOrderNumber, MAX(DisplayOrderNumber) LastDisplayOrderNumber, 
       COUNT(*) parties
from Party 
where Case_id in ( select distinct Case_id
                   from Party p
				     join Subjurisdiction s
					   on p.ClientSubjurisdiction_id = s.Id
					 join Jurisdiction j
					   on s.Jurisdiction_id = j.Id
				   where j.JurisdictionCode = 'L067AD'
				  ) 
group by Case_id
having MAX(DisplayOrderNumber) - MIN(DisplayOrderNumber) + 1 != COUNT(*)

-- 128 cases with gaps in the display order for parties.


-- Here's an example:

select *
from Party
where Case_id = 8031109
order by DisplayOrderNumber

-- and another one:

select *
from Party
where Case_id = 26305279
order by DisplayOrderNumber

