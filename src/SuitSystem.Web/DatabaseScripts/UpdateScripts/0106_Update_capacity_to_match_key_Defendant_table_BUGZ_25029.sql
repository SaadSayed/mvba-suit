IF exists (
select * 
from Defendant where Capacity = 'Personal Liability'
)
begin
	update [Defendant] set [Capacity] = 'personalliablity' where [Capacity] = 'Personal Liability'
	update [Defendant] set [Capacity] = 'nopersonalliablity' where [Capacity] = 'No Personal Liability'
	update [Defendant] set [Capacity] = 'judgmentlienholder' where [Capacity] = 'Judgment Lienholder'
end
