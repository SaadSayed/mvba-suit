

select c.CaseStatus, c.SuitType, c.CauseNumber, cty.Name, count(*) Cases
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where SuitType in ('taxwarrant', 'suit')
  and CauseNumber is null
  and ltrim(rtrim(PlaintiffStyling)) in
                          ( 'Pecos Barstow Toyah Independent School District',
                            'Pecos-Barstow-Toyah Independent School District',
							'Pecos Barstow Toyah Independent School District et al',
							'Pecos-Barstow-Toyah Independent School Districtet al',
							'Reeves County Appraisal District',
							'Reeves County Appraisal District et al'
						   )
group by c.CaseStatus, c.SuitType, c.CauseNumber, cty.Name


select cty.Name "Filing County", c.ControlNumber "Control Number", c.CauseNumber "Cause Number",
       PlaintiffStyling "Plaintiff Styling", c.DefendantStyling "Defendant Styling",
	   --format(c.DateCreated, 'MM/dd/yyyy') "Create Date", format(c.FileDate, 'MM/dd/yyyy') "Date Filed",
	   --format(c.JudgmentDate, 'MM/dd/yyyy') "Judgment Date",
	   c.CaseStatus "Case Status", 'http://impact/#/suitCase/' + c.ControlNumber "Case Link", c.CaseAlert "Case Alert"
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where SuitType in ('taxwarrant', 'suit')
  and CauseNumber is null
  and ltrim(rtrim(PlaintiffStyling)) in
                          ( 'Pecos Barstow Toyah Independent School District',
                            'Pecos-Barstow-Toyah Independent School District',
							'Pecos Barstow Toyah Independent School District et al',
							'Pecos-Barstow-Toyah Independent School Districtet al',
							'Reeves County Appraisal District',
							'Reeves County Appraisal District et al'
						   )
order by ltrim(rtrim(PlaintiffStyling))


update c
set PlaintiffStyling = 'Pecos-Barstow-Toyah Independent School District et al'
from [Case] c
where SuitType in ('taxwarrant', 'suit')
  and CauseNumber is null
  and ltrim(rtrim(PlaintiffStyling)) in ( 'Pecos Barstow Toyah Independent School District',
                            'Pecos-Barstow-Toyah Independent School District',
							'Pecos Barstow Toyah Independent School District et al',
							'Pecos-Barstow-Toyah Independent School Districtet al',
							'Reeves County Appraisal District',
							'Reeves County Appraisal District et al'
						   )

select c.CaseStatus, c.SuitType, c.CauseNumber, cty.Name, count(*) Cases
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where SuitType in ('taxwarrant', 'suit')
  and CauseNumber is null
  and ltrim(rtrim(PlaintiffStyling)) in
                          ( 'Pecos Barstow Toyah Independent School District',
                            'Pecos-Barstow-Toyah Independent School District',
							'Pecos Barstow Toyah Independent School District et al',
							'Pecos-Barstow-Toyah Independent School Districtet al',
							'Reeves County Appraisal District',
							'Reeves County Appraisal District et al'
						   )
group by c.CaseStatus, c.SuitType, c.CauseNumber, cty.Name
