

-- A request has been made to change the attorney information for
-- all suits where Williamson County and Milam County are listed 
--as plaintiffs:

-- Signing Attorney: Connor Buchanan
-- Secondary Attorney: Harvey Allen 

-- Plaintiffs w/ Milam or Williamson County in the name, but do not have
-- the Jurisdiction set (via ClientSubjurisdiction_id)

select c.ControlNumber, c.CauseNumber, c.PlaintiffStyling, 
       c.DefendantStyling, p.Name PlaintiffName, p.ClientType, p.PartyType, 
       j.ContractSortName JurisdictionName,
       'http://impact/Case/Details/' + cast( c.Id as varchar) CaseUrl 
from Party p
  left join Subjurisdiction s
    on p.ClientSubjurisdiction_id = s.Id
  left join Jurisdiction j
    on s.Jurisdiction_id = j.Id
  join [Case] c
    on p.Case_id = c.Id
where p.PartyType in ('plaintiff', 'intervenor')
 and (p.Name like '%Williamson%'
   or p.Name like '%Milam%')
 and j.ContractSortName is null
order by c.Id

-- 9 rows. Sent to Aeridy for review.

select c.ControlNumber, c.CauseNumber, c.SuitType, c.FileDate,
       c.PlaintiffStyling, c.DefendantStyling, p.Name PlaintiffName,
       p.ClientType, p.PartyType, j.ContractSortName JurisdictionName,
       'http://iMPACT/Case/Details/' + CAST(c.Id as varchar) CaseUrl
from Party p
  left join Subjurisdiction s
    on p.ClientSubjurisdiction_id = s.Id
  left join Jurisdiction j
    on s.Jurisdiction_id = j.Id
  join [Case] c
    on p.Case_id = c.Id
where p.PartyType in ('plaintiff', 'intervenor')
   and (p.Name like '%Williamson%'
     or p.Name like '%Milam%')
order by c.Id desc

-- 6,096 plaintiffs or intervenors that have Williamson or Milam in the Plaintiff Name.

select p.Case_id, COUNT(*)
from Party p
where p.PartyType in ('plaintiff', 'intervenor')
  and (p.Name like '%Williamson%'
    or p.Name like '%Milam%')
group by p.Case_id
having COUNT(*) > 1
order by COUNT(*) desc

-- 22 cases have 2 plaintiffs or intervenors and 1 case has 3 plaintiffs or intervenors with Williamson or Milam in the name.
 
select distinct c.ControlNumber, c.CauseNumber, c.PlaintiffStyling, 
                c.DefendantStyling
from Party p
  left join Subjurisdiction s
    on p.ClientSubjurisdiction_id = s.Id
  left join Jurisdiction j
    on s.Jurisdiction_id = j.Id
  join [Case] c
    on p.Case_id = c.Id
where p.PartyType in ('plaintiff', 'intervenor')
  and (p.Name like '%Williamson%'
    or p.Name like '%Milam%')

-- 6,072 individual suits or interventions


-- Searching by Jurisdiction for the Plaintiff:

select c.ControlNumber, c.CauseNumber, c.SuitType, c.FileDate,
       c.PlaintiffStyling, c.DefendantStyling, p.Name PlaintiffName,
       p.ClientType, p.PartyType, j.ContractSortName JurisdictionName,
       'http://iMPACT/Case/Details/' + CAST(c.Id as varchar) CaseUrl
from Party p
  join Subjurisdiction s
    on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
  join [Case] c
    on p.Case_id = c.Id
where p.PartyType in ('plaintiff', 'intervenor')
  and ( j.ContractSortName = 'Milam County'
     or j.ContractSortName = 'Williamson County' 
       ) 
order by c.Id desc

-- 6,100 plaintiffs or intervenors that have Williamson or Milam in the Plaintiff Name.

select p.Case_id, COUNT(*)
from Party p
  join Subjurisdiction s
    on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
  join [Case] c
    on p.Case_id = c.Id
where p.PartyType in ('plaintiff', 'intervenor')
  and ( j.ContractSortName = 'Milam County'
     or j.ContractSortName = 'Williamson County' 
       ) 
group by p.Case_id
having COUNT(*) > 1
order by COUNT(*) desc

-- 31 cases with multiple plaintiffs or intervenors with Williamson
--    or Milam in the name (1 case has 5, the rest have 2) 

select distinct c.Id, c.ControlNumber, c.CauseNumber, c.PlaintiffStyling, 
               c.DefendantStyling
from Party p
  join Subjurisdiction s
    on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
  join [Case] c
    on p.Case_id = c.Id
where p.PartyType in ('plaintiff', 'intervenor')
  and ( j.ContractSortName = 'Milam County'
     or j.ContractSortName = 'Williamson County' 
       ) 

-- 6,066 individual suits or interventions


-- Which cases are found only by name or by jurisdiction, but not both: 

select x.ControlNumber, x.CauseNumber, x.PlaintiffStyling, x.DefendantStyling,
       'http://impact/Case/Details/' + cast(x.Id as varchar) CaseUrl
from ( select distinct c.Id, c.ControlNumber, c.CauseNumber, c.PlaintiffStyling, 
                       c.DefendantStyling
       from Party p
         left join Subjurisdiction s
           on p.ClientSubjurisdiction_id = s.Id
         left join Jurisdiction j
           on s.Jurisdiction_id = j.Id
         join [Case] c
           on p.Case_id = c.Id
       where p.PartyType in ('plaintiff', 'intervenor')
         and (p.Name like '%Williamson%'
           or p.Name like '%Milam%')
      ) x
   full join ( select distinct c.Id, c.ControlNumber, c.CauseNumber, c.PlaintiffStyling, 
                 c.DefendantStyling
          from Party p
            join Subjurisdiction s
              on p.ClientSubjurisdiction_id = s.Id
            join Jurisdiction j
              on s.Jurisdiction_id = j.Id
            join [Case] c
              on p.Case_id = c.Id
          where p.PartyType in ('plaintiff', 'intervenor')
            and ( j.ContractSortName = 'Milam County'
               or j.ContractSortName = 'Williamson County'
               ) 
         ) y
  on x.Id = y.Id
where x.Id is null
  or y.Id is null

-- Aeridy reviewed these cases and determined that we want to include
-- them in the conversion. So, we'll use the plaintiff name version
-- of the query for the update.
  

select * from Attorney where Name = 'Connor Buchanan'

select * from Attorney where Name = 'Harvey Allen'

update [Case] 
set SigningAttorney_id = ( select Id from Attorney where Name = 'Connor Buchanan'),
    SecondaryAttorney_id = ( select id from Attorney where Name = 'Harvey Allen' )
where Id in ( select distinct Case_id
              from Party
              where PartyType in ('plaintiff', 'intervenor')
                and ( Name like '%Williamson%'
                  or  Name like '%Milam%' )
            )

-- 6,072 rows updated            