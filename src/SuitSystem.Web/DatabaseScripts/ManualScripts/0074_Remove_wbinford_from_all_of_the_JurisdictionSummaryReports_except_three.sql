
select count(*)
from JurisdictionSummaryReportRecipient jsrr
  join [User] u
    on jsrr.User_Id = u.Id
where u.LoginName = 'wbinford'

select jsrr.*, u.LoginName, j.JurisdictionCode, j.ContractSortName
from JurisdictionSummaryReportRecipient jsrr
  join [User] u
    on jsrr.User_Id = u.Id
  join Jurisdiction j
    on jsrr.Jurisdiction_id = j.Id
where u.LoginName = 'wbinford'
  and j.JurisdictionCode in ('L001', 'L193', 'L246')

delete jsrr
from JurisdictionSummaryReportRecipient jsrr
  join [User] u
    on jsrr.User_Id = u.Id
  join Jurisdiction j
    on jsrr.Jurisdiction_id = j.Id
where u.LoginName = 'wbinford'
  and j.JurisdictionCode not in ('L001', 'L193', 'L246')


select jsrr.*, u.LoginName, j.JurisdictionCode, j.ContractSortName
from JurisdictionSummaryReportRecipient jsrr
  join [User] u
    on jsrr.User_Id = u.Id
  join Jurisdiction j
    on jsrr.Jurisdiction_id = j.Id
where u.LoginName = 'wbinford'
