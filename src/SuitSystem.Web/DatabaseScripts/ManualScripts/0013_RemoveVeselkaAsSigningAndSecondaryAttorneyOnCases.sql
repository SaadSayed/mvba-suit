
select cty.Name County, count(*)
from [Case] c
  join Attorney a
    on c.SigningAttorney_id = a.Id
  join County cty
    on c.FilingCounty_id = cty.Id        
where a.Name like '%Veselka%'
group by a.Name, cty.Name
order by cty.Name


select cty.Name County, count(*)
from [Case] c
  join Attorney a
    on c.SecondaryAttorney_id = a.Id
  join County cty
    on c.FilingCounty_id = cty.Id        
where a.Name like '%Veselka%'
group by a.Name, cty.Name
order by cty.Name

update c
set c.SigningAttorney_id = ( select id from Attorney where Name = 'Javier Gutierrez')
from [Case] c
  join Attorney a
    on c.SigningAttorney_id = a.Id
  join County cty
    on c.FilingCounty_id = cty.Id        
where a.Name like '%Veselka%'
  and cty.Name in ('Kerr', 'Refugio')
  
update c
set c.SigningAttorney_id = ( select id from Attorney where Name = 'John O''Connell')
from [Case] c
  join Attorney a
    on c.SigningAttorney_id = a.Id
  join County cty
    on c.FilingCounty_id = cty.Id        
where a.Name like '%Veselka%'
  and cty.Name in ('Callahan', 'Dawson', 'Eastland', 'Lynn',
				   'Shackelford', 'Stephens', 'Taylor', 'Terry')  
 
update c
set c.SigningAttorney_id = ( select id from Attorney where Name = 'Keith Treadway' )
from [Case] c
  join Attorney a
    on c.SigningAttorney_id = a.Id
  join County cty
    on c.FilingCounty_id = cty.Id        
where a.Name like '%Veselka%'
  and cty.Name in ('Brazos', 'Hardin', 'Jefferson', 'Newton')  
  
  
update c
set c.SigningAttorney_id = ( select id from Attorney where Name = 'Matthew Tepper' )
from [Case] c
  join Attorney a
    on c.SigningAttorney_id = a.Id
  join County cty
    on c.FilingCounty_id = cty.Id        
where a.Name like '%Veselka%'
  and cty.Name in ('Bexar', 'Guadalupe', 'Matagorda', 'Wharton')
  
  
update c
set c.SigningAttorney_id = ( select id from Attorney where Name = 'Noe Reyes' )
from [Case] c
  join Attorney a
    on c.SigningAttorney_id = a.Id
  join County cty
    on c.FilingCounty_id = cty.Id        
where a.Name like '%Veselka%'
  and cty.Name in ('Bastrop', 'Calhoun')
      
    
update c
set c.SecondaryAttorney_id = null
from [Case] c
  join Attorney a
    on c.SecondaryAttorney_id = a.Id
where a.Name like '%Veselka%'


select cty.Name County, count(*)
from [Case] c
  join Attorney a
    on c.SigningAttorney_id = a.Id
  join County cty
    on c.FilingCounty_id = cty.Id        
where a.Name like '%Veselka%'
group by a.Name, cty.Name
order by cty.Name


select cty.Name County, count(*)
from [Case] c
  join Attorney a
    on c.SecondaryAttorney_id = a.Id
  join County cty
    on c.FilingCounty_id = cty.Id        
where a.Name like '%Veselka%'
group by a.Name, cty.Name
order by cty.Name