
drop table #LeonAccounts

select distinct bpa.EnterpriseId
into #LeonAccounts
from BankruptcyPropertyAccount bpa
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
where j.ContractSortName = 'Leon County'
  and bpa.EnterpriseId != 0
 

insert into #LeonAccounts 
select distinct tpa.EnterpriseId
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
where j.ContractSortName = 'Leon County'
  and tpa.EnterpriseId != 0
  
select 'insert all' insertStr
union  
select 'into wmb_impact_accounts ( property_account_id ) values (' + cast(EnterpriseId as varchar) + ')' insertStr
from ( select distinct EnterpriseId
       from #LeonAccounts
     ) a
union
select 'select * from dual' insertStr
order by insertStr


