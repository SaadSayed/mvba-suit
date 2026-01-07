
-- Find duplicate citations using the new natural key: Defendant_id, CitationDate, ServiceAddress:

select Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null') ServiceAddress, min(Id) MinId, max(id) MaxId,
       count(*) citations
from Citation
group by Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null')
having count(*) > 1
order by count(*) desc

-- 228 duplicates

-- How many of the duplicate citations have different data in other fields (excluding fields previously shown to be null for all duplicates):

select c.ControlNumber [Control Number], c.CauseNumber [Cause Number], c.DateCreated [Case Date Created], c.FileDate [File Date], 'http://impact/#/suitCase/' + c.ControlNumber [Case Url],
       'http://impact/#/defendant/' + cast(c.Id as varchar) + '/' + cast(d.Id as varchar) + '/edit' [Defendant Url],
       'http://impact/#/citation/' + cast(c.Id as varchar) + '/' + cast(d.Id as varchar) + '/' + cast (fc.Id as varchar) + '/edit' [Citation Url],
       d.Capacity, d.DefendantType [Defendant Type], d.Name [Defendant Name], d.ServiceType [Defendant Service Type], d.ServiceParty [Defendant Service Party],
       fc.Defendant_id, fc.CitationDate [Citation Date], fc.ServiceAddress [Service Address],
       fc.Id [First Citation ID], lc.Id [Last Citation ID],
       fc.ServiceType [First Citation Service Type], lc.ServiceType [Last Citation Service Type],
	   fc.Outcome [First Citation Outcome], lc.Outcome [Last Citation Outcome],
	   fc.Comments [First Citation Comments] , lc.Comments [Last Citation Comments],
	   fc.IssueDate [Last Citation Issue Date], lc.IssueDate [Last Citation Issue Date],
	   fc.OutcomeDate [Last Citation Outcome Date], lc.OutcomeDate [Last Citation Outcome Date],
	   fc.ReturnDate [First Citation Return Date], lc.ReturnDate [Last Citation Return Date]
from ( select Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null') ServiceAddress, min(Id) MinId, max(id) MaxId,
              count(*) citations
       from Citation
       group by Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null')
       having count(*) > 1
	  ) a
  join Defendant d
    on a.Defendant_id = d.Id
  join [Case] c
    on d.Case_id = c.Id
  join Citation fc
    on a.Defendant_id = fc.Defendant_id
    and a.CitationDate = fc.CitationDate
	and IsNull(a.ServiceAddress, 'Null') = IsNull(fc.ServiceAddress, 'Null')
	and a.MinId = fc.Id
  join Citation lc
    on a.Defendant_id = lc.Defendant_id
    and a.CitationDate = lc.CitationDate
	and IsNull(a.ServiceAddress, 'Null') = IsNull(lc.ServiceAddress, 'Null')
	and a.MaxId = lc.Id
where IsNull(fc.ServiceType, 'Null') != IsNull(lc.ServiceType, 'Null')
  or IsNull(fc.Outcome, 'Null') != IsNull(lc.Outcome, 'Null')
  or IsNull(fc.Comments, 'Null') != IsNull(lc.Comments, 'Null')
  or IsNull(fc.IssueDate, '1/1/1900') != IsNull(lc.IssueDate, '1/1/1900')
  or IsNull(fc.OutcomeDate, '1/1/1900') != IsNull(lc.OutcomeDate, '1/1/1900')
  or IsNull(fc.ReturnDate, '1/1/1900') != IsNull(lc.ReturnDate, '1/1/1900')
order by c.DateCreated desc, a.CitationDate, a.Defendant_id

-- For duplicate citations with different data, delete the one without follow up data.

select *
from Citation
where Defendant_id = 175470404  
  and CitationDate between '08/11/2022' and '08/12/2022'
  and ServiceAddress = '1901 E Voorhees St Ste C, Danville, Vermilion County, Illinois 61834-4512'
  and Outcome is null
  and Comments is null
  and IssueDate is null
  and OutComeDate is null
  and ReturnDate is null
  and id = 175790615

 
delete
from Citation
where Defendant_id = 175470404  
  and CitationDate between '08/11/2022' and '08/12/2022'
  and ServiceAddress = '1901 E Voorhees St Ste C, Danville, Vermilion County, Illinois 61834-4512'
  and Outcome is null
  and Comments is null
  and IssueDate is null
  and OutComeDate is null
  and ReturnDate is null
  and id = 175790615


select *
from Citation
where Defendant_id = 173830712  
  and CitationDate between '08/19/2022' and '08/20/2022'
  and ServiceAddress = '2301 Waldrop Dr, Abilene, Taylor County, Texas 79606-5823'
  and Outcome is null
  and Comments is null
  and IssueDate is null
  and OutComeDate is null
  and ReturnDate is null
  and id = 176061906
  
delete
from Citation
where Defendant_id = 173830712  
  and CitationDate between '08/19/2022' and '08/20/2022'
  and ServiceAddress = '2301 Waldrop Dr, Abilene, Taylor County, Texas 79606-5823'
  and Outcome is null
  and Comments is null
  and IssueDate is null
  and OutComeDate is null
  and ReturnDate is null
  and id = 176061906


-- Per Aeridy: On this one, delete the certified mail on 9/16 at 8:57 http://impact/#/defendant/175030858/175036879/edit

select *
from Citation
where Defendant_id = 175036879  
  and CitationDate between '09/16/2022' and '09/17/2022'
  and ServiceAddress = '1013 North Blvd, Universal City, Bexar County, Texas 78148-3914'
  and ServiceType = 'certified'
  and Outcome is null
  and Comments is null
  and IssueDate is null
  and OutComeDate is null
  and ReturnDate is null
  and id = 177219042

delete
from Citation
where Defendant_id = 175036879  
  and CitationDate between '09/16/2022' and '09/17/2022'
  and ServiceAddress = '1013 North Blvd, Universal City, Bexar County, Texas 78148-3914'
  and ServiceType = 'certified'
  and Outcome is null
  and Comments is null
  and IssueDate is null
  and OutComeDate is null
  and ReturnDate is null
  and id = 177219042


-- Confirm that there are no more duplicate citations using all of the data fields. The previous 
-- query took advantage of the fact that several fields were null for duplicate citations.

select c.ControlNumber [Control Number], c.CauseNumber [Cause Number], c.DateCreated [Case Date Created], c.FileDate [File Date], 'http://impact/#/suitCase/' + c.ControlNumber [Case Url],
       'http://impact/#/defendant/' + cast(c.Id as varchar) + '/' + cast(d.Id as varchar) + '/edit' [Defendant Url],
       'http://impact/#/citation/' + cast(c.Id as varchar) + '/' + cast(d.Id as varchar) + '/' + cast (fc.Id as varchar) + '/edit' [Citation Url],
       d.Capacity, d.DefendantType [Defendant Type], d.Name [Defendant Name], d.ServiceType [Defendant Service Type], d.ServiceParty [Defendant Service Party],
       fc.Defendant_id, fc.CitationDate [Citation Date], fc.ServiceAddress [Service Address],
       fc.Id [First Citation ID], lc.Id [Last Citation ID],
       fc.ServiceType [First Citation Service Type], lc.ServiceType [Last Citation Service Type],
	   fc.Outcome [First Citation Outcome], lc.Outcome [Last Citation Outcome],
	   fc.Comments [First Citation Comments] , lc.Comments [Last Citation Comments],
	   fc.IssueDate [Last Citation Issue Date], lc.IssueDate [Last Citation Issue Date],
	   fc.OutcomeDate [Last Citation Outcome Date], lc.OutcomeDate [Last Citation Outcome Date],
	   fc.ReturnDate [First Citation Return Date], lc.ReturnDate [Last Citation Return Date],
	   fc.SecretaryOfStateType, lc.SecretaryOfStateType,
	   fc.ServiceParty, lc.ServiceParty,
	   fc.ServicePartyType, lc.ServicePartyType,
	   fc.FirstPublicationDate, lc.FirstPublicationDate,
	   fc.SecondPublicationDate, lc.SecondPublicationDate,
	   fc.Newspaper_id, lc.Newspaper_id
from ( select Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null') ServiceAddress, min(Id) MinId, max(id) MaxId,
              count(*) citations
       from Citation
       group by Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null')
       having count(*) > 1
	  ) a
  join Defendant d
    on a.Defendant_id = d.Id
  join [Case] c
    on d.Case_id = c.Id
  join Citation fc
    on a.Defendant_id = fc.Defendant_id
    and a.CitationDate = fc.CitationDate
	and IsNull(a.ServiceAddress, 'Null') = IsNull(fc.ServiceAddress, 'Null')
	and a.MinId = fc.Id
  join Citation lc
    on a.Defendant_id = lc.Defendant_id
    and a.CitationDate = lc.CitationDate
	and IsNull(a.ServiceAddress, 'Null') = IsNull(lc.ServiceAddress, 'Null')
	and a.MaxId = lc.Id
where IsNull(fc.ServiceType, 'Null') != IsNull(lc.ServiceType, 'Null')
  or IsNull(fc.Outcome, 'Null') != IsNull(lc.Outcome, 'Null')
  or IsNull(fc.Comments, 'Null') != IsNull(lc.Comments, 'Null')
  or IsNull(fc.IssueDate, '1/1/1900') != IsNull(lc.IssueDate, '1/1/1900')
  or IsNull(fc.OutcomeDate, '1/1/1900') != IsNull(lc.OutcomeDate, '1/1/1900')
  or IsNull(fc.ReturnDate, '1/1/1900') != IsNull(lc.ReturnDate, '1/1/1900')
  or IsNull(fc.SecretaryOfStateType, 'Null') != IsNull(lc.SecretaryOfStateType, 'Null')
  or IsNull(fc.ServiceParty, 'Null') != IsNull(lc.ServiceParty, 'Null')
  or IsNull(fc.ServicePartyType, 'Null') != IsNull(lc.ServicePartyType, 'Null')
  or IsNull(fc.FirstPublicationDate, '1/1/1900') != IsNull(lc.FirstPublicationDate, '1/1/1900')
  or IsNull(fc.SecondPublicationDate, '1/1/1900') != IsNull(lc.SecondPublicationDate, '1/1/1900')
  or IsNull(fc.Newspaper_id, -1) != IsNull(lc.Newspaper_id, -1)
order by c.DateCreated desc, a.CitationDate, a.Defendant_id

-- For duplicate citations with the same data, delete the one added last.

select c.*
from Citation c
  join ( select Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null') ServiceAddress, min(Id) MinId, max(id) MaxId,
                count(*) citations
         from Citation
         group by Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null')
         having count(*) > 1
		) a
  on c.Id = a.MaxId

delete c
from Citation c
  join ( select Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null') ServiceAddress, min(Id) MinId, max(id) MaxId,
                count(*) citations
         from Citation
         group by Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null')
         having count(*) > 1
		) a
  on c.Id = a.MaxId

-- Run it a second time for the citation that was duplicated three times.

select c.*
from Citation c
  join ( select Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null') ServiceAddress, min(Id) MinId, max(id) MaxId,
                count(*) citations
         from Citation
         group by Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null')
         having count(*) > 1
		) a
  on c.Id = a.MaxId

delete c
from Citation c
  join ( select Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null') ServiceAddress, min(Id) MinId, max(id) MaxId,
                count(*) citations
         from Citation
         group by Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null')
         having count(*) > 1
		) a
  on c.Id = a.MaxId


-- Verify that there are no more duplicates using the new natural key.

select Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null') ServiceAddress, min(Id) MinId, max(id) MaxId,
       count(*) citations
from Citation
group by Defendant_id, CitationDate, IsNull(ltrim(rtrim(ServiceAddress)), 'Null')
having count(*) > 1
order by count(*) desc

-- None. Yay!