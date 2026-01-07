
-- No need for a guard clause. The script is idempotent.

update bp
  set bp.DisplayOrderNumber = nbp.DisplayOrderNumber
from JurisdictionBTotalsBucketPriority bp
  join ( select Id, jurisdiction_id, BTotalsBucketType,
	            rank () over (partition by Jurisdiction_id order by Jurisdiction_id, DisplayOrderNumber) DisplayOrderNumber 
		 from JurisdictionBTotalsBucketPriority		 
		) nbp
  on bp.Id = nbp.id

