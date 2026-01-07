-- Clean up accounts that have the same display order number 

update sc
set sc.DisplayOrderNumber = q.newDisplayOrderNumber
from (  select Setting_id, Id SettingCase_id, Withdrawn, DisplayOrderNumber, 
			   ROW_NUMBER ( ) over ( partition by Setting_id order by Setting_id, Withdrawn, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from SettingCase
		where Setting_id in ( select distinct Setting_id
							  from SettingCase
							  group by Setting_id, DisplayOrderNumber
							  having COUNT(*) > 1
							 )        
	) q
  join SettingCase sc
    on q.SettingCase_id = sc.Id

-- Reorder accounts not sequential

update sc
set sc.DisplayOrderNumber = q.newDisplayOrderNumber
from ( select Setting_id, Id SettingCase_id, Withdrawn, DisplayOrderNumber, ROW_NUMBER ( ) 
			  over ( partition by Setting_id order by Setting_id, Withdrawn, DisplayOrderNumber, Id ) newDisplayOrderNumber
	   from SettingCase 
	  ) q
  join SettingCase sc
    on q.SettingCase_id = sc.Id
where q.DisplayOrderNumber != q.newDisplayOrderNumber