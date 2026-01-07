

-- Per FogBugz case 60719, Aeridy requested to change the attorney information for
-- all suits where Henderson County and Grimes County are listed 
--as plaintiffs:

-- For Grimes County:
--	Signing Attorney: Harvey
--	Secondary Attorney: Keith

-- For Henderson and Van Zandt counties:
--	Signing Attorney: Liz
--	Secondary Attorney: Conner

select cty.Name FilingCounty, a.Name SigningAttorney, b.Name SecondaryAttorney, COUNT(*)
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney a
    on c.SigningAttorney_id = a.Id
  left join Attorney b
    on c.SecondaryAttorney_id = b.Id
where cty.Name in ('Henderson', 'Grimes', 'Van Zandt')
group by cty.Name, a.Name, b.Name
order by cty.Name, a.Name, b.Name

-- Henderson and Van Zandt

select * from Attorney where Name = 'Mary Vaughn'

select * from Attorney where Name = 'Connor Buchanan'

update [Case] 
set SigningAttorney_id = ( select Id from Attorney where Name = 'Mary Vaughn'),
    SecondaryAttorney_id = ( select Id from Attorney where Name = 'Connor Buchanan' )
where Id in ( select distinct c.Id
              from [Case] c
			    join County cty
				  on c.FilingCounty_id = cty.Id
		      where cty.Name in ('Henderson', 'Van Zandt')
            )

-- 4,406 rows updated     

-- Grimes       

select * from Attorney where Name = 'Harvey Allen'

select * from Attorney where Name = 'Keith Treadway'

update [Case] 
set SigningAttorney_id = ( select Id from Attorney where Name = 'Harvey Allen'),
    SecondaryAttorney_id = ( select Id from Attorney where Name = 'Keith Treadway' )
where Id in ( select distinct c.Id
              from [Case] c
			    join County cty
				  on c.FilingCounty_id = cty.Id
		      where cty.Name in ('Grimes')
            )

-- 1,554 rows updated


select cty.Name FilingCounty, a.Name SigningAttorney, b.Name SecondaryAttorney, COUNT(*)
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney a
    on c.SigningAttorney_id = a.Id
  left join Attorney b
    on c.SecondaryAttorney_id = b.Id
where cty.Name in ('Henderson', 'Grimes', 'Van Zandt')
group by cty.Name, a.Name, b.Name
order by cty.Name, a.Name, b.Name
