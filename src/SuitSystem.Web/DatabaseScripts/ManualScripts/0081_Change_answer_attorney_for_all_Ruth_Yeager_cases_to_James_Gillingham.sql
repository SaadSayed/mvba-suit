
/* Ruth Yeager has been replaced as an Assistant US Attorney by James 
   Gillingham. So, we are updating all answers where Ruth Yeager was the
   attorney (representing the IRS, but we're keying off her bar number)
   to have James Gillingham be the new attorney.

   We are updating the answers because we don't have a concept of an 
   attorney for a case outside of the answers. We are working to add 
   that concept separately.

*/

/* Queries used to identify the case, defendant, and answer information


-- Ms. Yeager's answers:

select count(*)
from Answer a
where ( a.AttorneyName like '%Ruth%'
  and a.AttorneyName like '%Yeager%')
  or a.AttorneyBarNumber = '09092700'

-- 573 answers

select count(*)
from Answer a
  join DefendantAnswer da
    on a.Id = da.Answer_Id
where ( a.AttorneyName like '%Ruth%'
  and a.AttorneyName like '%Yeager%')
  or a.AttorneyBarNumber = '09092700'

-- for 578 defendants

-- Details for spreadsheet:

select distinct c.ControlNumber, c.CauseNumber, c.CaseStatus,
    c.PlaintiffStyling, c.DefendantStyling,
    d.Capacity, d.DefendantType, d.Name DefendantName,
    a.AttorneyName, a.AttorneyBarNumber,
    a.AnswerType, a.AnswerDate,
    'http://impact/#/suitCase/' + cast(c.Id as varchar)  CaseUrl,
    'http://impact/#/defendant/' + cast(c.Id as varchar) + '/' + cast(da.Defendant_id as varchar) + '/edit' DefendantUrl,
    'http://impact/#/answer/' + cast(c.Id as varchar) + '/' + cast(da.Defendant_id as varchar) + '/' + cast(a.Id as varchar) + '/edit' AnswerUrl
from Answer a
  left join DefendantAnswer da
    on a.Id = da.Answer_id
  left join Defendant d
    on da.Defendant_id = d.Id
  left join [Case] c
    on a.Case_id = c.Id
where ( a.AttorneyName like '%Ruth%'
  and a.AttorneyName like '%Yeager%')
  or a.AttorneyBarNumber = '09092700'
order by a.AnswerDate desc


-- Mr. Gillingham's answers:

select count(*)
from Answer a
where ( a.AttorneyName like '%James%'
  and a.AttorneyName like '%Gillingham%')
  or a.AttorneyBarNumber = '24065295'

-- 7 answers

select count(*)
from Answer a
  join DefendantAnswer da
    on a.Id = da.Answer_Id
where ( a.AttorneyName like '%James%'
  and a.AttorneyName like '%Gillingham%')
  or a.AttorneyBarNumber = '24065295'

-- for 7 defendants

select distinct c.ControlNumber, c.CauseNumber, c.CaseStatus,
    c.PlaintiffStyling, c.DefendantStyling,
    d.Capacity, d.DefendantType, d.Name DefendantName,
	a.AttorneyName, a.AttorneyBarNumber,
    a.AnswerType, a.AnswerDate,
    'http://impact/#/suitCase/' + cast(c.Id as varchar)  CaseUrl,
    'http://impact/#/defendant/' + cast(c.Id as varchar) + '/' + cast(da.Defendant_id as varchar) + '/edit' DefendantUrl,
    'http://impact/#/answer/' + cast(c.Id as varchar) + '/' + cast(da.Defendant_id as varchar) + '/' + cast(a.Id as varchar) + '/edit' AnswerUrl
from Answer a
  left join DefendantAnswer da
    on a.Id = da.Answer_id
  left join Defendant d
    on da.Defendant_id = d.Id
  left join [Case] c
    on a.Case_id = c.Id
where ( a.AttorneyName like '%James%'
  and a.AttorneyName like '%Gillingham%')
  or a.AttorneyBarNumber = '24065295'
order by a.AnswerDate desc

*/


update Answer
set AttorneyName = 'James Garland Gillingham',
    AttorneyBarNumber = '24065295',
	AttorneyFirmName = 'Assistant United States Attorney', 
	AttorneyCareOf = null,
	AttorneyStreet = '110 N College Ave Ste 700',
	AttorneyCity = 'Tyler',
	AttorneyState = 'tx',
	AttorneyZipCode = '75702',
	AttorneyZipPlus = '7237',
	AttorneyPhoneNumber = '9035901400',
	AttorneyPhoneExtension = null,
	AttorneyFaxNumber = '9035901436',
	AttorneyFaxExtension = null,
	AttorneyEmailAddress = 'james.gillingham@usdoj.gov',
	AdLitemAppointmentDate = null,
	AttorneyEFileTexasServiceContactGuid = null,
	AttorneyEFileTexasServiceContactEmail = null,
	AttorneyEFileTexasServiceContactLastUpdated = null
where id in ( select id
              from Answer a
			  where ( a.AttorneyName like '%Ruth%'
                  and a.AttorneyName like '%Yeager%'
				    )
                   or a.AttorneyBarNumber = '09092700'
             )
