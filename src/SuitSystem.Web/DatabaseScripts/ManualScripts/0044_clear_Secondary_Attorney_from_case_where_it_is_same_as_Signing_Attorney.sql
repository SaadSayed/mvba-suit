
select *
from [case]
where SigningAttorney_id = SecondaryAttorney_id


update [Case]
set SecondaryAttorney_id = null
where SigningAttorney_id = SecondaryAttorney_id


select *
from [case]
where SigningAttorney_id = SecondaryAttorney_id
