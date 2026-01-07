
select (count(distinct Jurisdiction_id))
from JurisdictionSummaryReportRecipient

select j.JurisdictionCode, j.ContractSortName, u.LoginName
from Jurisdiction j
  join JurisdictionSummaryReportRecipient jsrr
    on j.Id = jsrr.Jurisdiction_id
  join [User] u
    on jsrr.User_Id = u.Id
order by j.JurisdictionCode, u.LoginName

select count(*)
from JurisdictionSummaryReportRecipient jsrr
  join [User] u
    on jsrr.User_Id = u.Id
where u.LoginName = 'wbinford'

insert into JurisdictionSummaryReportRecipient
( Jurisdiction_id, [User_Id])
select distinct Jurisdiction_Id, (select id from [User] where loginName = 'wbinford') [User_id]
from JurisdictionSummaryReportRecipient
order by Jurisdiction_id

select j.JurisdictionCode, j.ContractSortName, u.LoginName
from Jurisdiction j
  join JurisdictionSummaryReportRecipient jsrr
    on j.Id = jsrr.Jurisdiction_id
  join [User] u
    on jsrr.User_Id = u.Id
order by j.JurisdictionCode, u.LoginName

select count(*)
from JurisdictionSummaryReportRecipient jsrr
  join [User] u
    on jsrr.User_Id = u.Id
where u.LoginName = 'wbinford'

