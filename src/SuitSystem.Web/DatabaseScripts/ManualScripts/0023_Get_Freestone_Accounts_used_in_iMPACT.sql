

select distinct bpa.EnterpriseId
into #FreestoneAccounts
from BankruptcyPropertyAccount bpa
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
where j.ContractSortName = 'Freestone County'
  and bpa.EnterpriseId != 0
 

insert into #FreestoneAccounts 
select distinct tpa.EnterpriseId
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
where j.ContractSortName = 'Freestone County'
  and tpa.EnterpriseId != 0
  
select 'insert all' insertStr
union  
select 'into wmb_impact_accounts ( property_account_id ) values (' + cast(EnterpriseId as varchar) + ')' insertStr
from ( select distinct EnterpriseId
       from #FreestoneAccounts
     ) a
union
select 'select * from dual' insertStr
order by insertStr