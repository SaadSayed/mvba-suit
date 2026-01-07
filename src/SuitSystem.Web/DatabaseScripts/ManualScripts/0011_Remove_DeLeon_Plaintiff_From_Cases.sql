

select j.Id JurisdictionId, j.ContractSortName JurisdictionName,
	   s.Id SubjurisdictionId, s.ContractSortName SubjurisdictionName
from Subjurisdiction s
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where j.ContractSortName = 'DeLeon I. S. D.'


select c.ControlNumber, c.CauseNumber, p.Id, p.Name, p.ClientType, p.DisplayOrderNumber, 
       p.InActive, p.PartyType, s.ContractSortName Subjurisdiction 
from Party p
  join [Case] c
    on p.Case_id = c.Id
  join Subjurisdiction s
    on p.ClientSubjurisdiction_id = s.Id
where ClientSubjurisdiction_id in ( select s.Id
                                    from Subjurisdiction s
                                      join Jurisdiction j
									    on s.Jurisdiction_id = j.Id
									where j.ContractSortName = 'DeLeon I. S. D.'
                                   )
order by CauseNumber


delete
from Party
where Id in ( select p.Id
			  from Party p
			  where ClientSubjurisdiction_id in ( select s.Id
												  from Subjurisdiction s
													join Jurisdiction j
													  on s.Jurisdiction_id = j.Id
												  where j.ContractSortName = 'DeLeon I. S. D.'
												)
			)

