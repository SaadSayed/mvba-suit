select cty.Name FilingCounty,
       sum(case when fa.Name = 'Javier Gutierrez' then 1 else 0 end) JavierSigningAttorneyCases,
       sum(case when sa.Name = 'Javier Gutierrez' then 1 else 0 end) JavierSecondaryAttorneyCases,
       sum(case when la.Name = 'Javier Gutierrez' then 1 else 0 end) JavierLegalAssistantCases,
       count(*) JavierOnTheCase
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
  left join LegalAssistant la
    on c.LegalAssistant_id = la.Id
where fa.name = 'Javier Gutierrez'
  or sa.name = 'Javier Gutierrez'
  or la.name = 'Javier Gutierrez'
group by cty.Name
order by cty.Name

select cty.Name FilingCounty, fa.Name SigningAttorney, sa.Name SecondaryAttorney
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
where fa.name = 'Javier Gutierrez'
  and cty.Name in ('Burnet', 'Calhoun', 'Llano', 'Refugio', 'Travis', 'Williamson')

select id from Attorney where name = 'Noe Reyes'

update c
set c.SigningAttorney_id = (select id from Attorney where name = 'Noe Reyes')
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
where fa.name = 'Javier Gutierrez'
  and cty.Name in ('Burnet', 'Calhoun', 'Llano', 'Refugio', 'Travis', 'Williamson')


select cty.Name FilingCounty, fa.Name SigningAttorney, sa.Name SecondaryAttorney
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
where fa.name = 'Javier Gutierrez'
  and cty.Name in ('Grimes')

select id from Attorney where name = 'Keith Treadway'

update c
set c.SigningAttorney_id = (select id from Attorney where name = 'Keith Treadway')
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
where fa.name = 'Javier Gutierrez'
  and cty.Name in ('Grimes')


select cty.Name FilingCounty, fa.Name SigningAttorney, sa.Name SecondaryAttorney
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
where fa.name = 'Javier Gutierrez'
  and cty.Name in ('Jim Hogg', 'Kerr', 'Real', 'Uvalde', 'ValVerde')


select id from Attorney where name = 'Anthony Peregoy'

update c
set c.SigningAttorney_id = (select id from Attorney where name = 'Anthony Peregoy')
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
where fa.name = 'Javier Gutierrez'
  and cty.Name in ('Jim Hogg', 'Kerr', 'Real', 'Uvalde', 'ValVerde')


select cty.Name FilingCounty, fa.Name SigningAttorney, sa.Name SecondaryAttorney
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
where sa.name = 'Javier Gutierrez'
  and cty.Name in ('Calhoun', 'Limestone')


update c
set c.SecondaryAttorney_id = null
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
where sa.name = 'Javier Gutierrez'
  and cty.Name in ('Calhoun', 'Limestone')


select cty.Name FilingCounty, fa.Name SigningAttorney, sa.Name SecondaryAttorney
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
where sa.name = 'Javier Gutierrez'
  and cty.Name in ('Grimes')

select id from Attorney where name = 'Harvey Allen'

update c
set c.SecondaryAttorney_id = (select id from Attorney where name = 'Harvey Allen')
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
where sa.name = 'Javier Gutierrez'
  and cty.Name in ('Grimes')


select cty.Name FilingCounty,
       sum(case when fa.Name = 'Javier Gutierrez' then 1 else 0 end) JavierSigningAttorneyCases,
       sum(case when sa.Name = 'Javier Gutierrez' then 1 else 0 end) JavierSecondaryAttorneyCases,
       sum(case when la.Name = 'Javier Gutierrez' then 1 else 0 end) JavierLegalAssistantCases,
       count(*) JavierOnTheCase
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
  left join LegalAssistant la
    on c.LegalAssistant_id = la.Id
where la.name = 'Javier Gutierrez'
group by cty.Name
order by cty.Name


select c.Id, c.ControlNumber, cty.Name FilingCounty, c.SecondaryAttorney_id, sa.Name SecondaryAttorney, la.Name LegalAssistant
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
  left join LegalAssistant la
    on c.LegalAssistant_id = la.Id
where la.name = 'Javier Gutierrez'
  and sa.name is not null
  and sa.name != 'Javier Gutierrez'

update c
set c.LegalAssistant_id = null
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join LegalAssistant la
    on c.LegalAssistant_id = la.Id
where la.name = 'Javier Gutierrez'

select cty.Name FilingCounty,
       sum(case when fa.Name = 'Javier Gutierrez' then 1 else 0 end) JavierSigningAttorneyCases,
       sum(case when sa.Name = 'Javier Gutierrez' then 1 else 0 end) JavierSecondaryAttorneyCases,
       sum(case when la.Name = 'Javier Gutierrez' then 1 else 0 end) JavierLegalAssistantCases,
       count(*) JavierOnTheCase
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  left join Attorney fa
    on c.SigningAttorney_id = fa.Id
  left join Attorney sa
    on c.SecondaryAttorney_id = sa.Id
  left join LegalAssistant la
    on c.LegalAssistant_id = la.Id
where fa.name = 'Javier Gutierrez'
  or sa.name = 'Javier Gutierrez'
  or la.name = 'Javier Gutierrez'
group by cty.Name
order by cty.Name

