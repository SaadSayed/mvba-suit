declare @numRows int

select @numRows = count(*)
from Hold
where [Key] = 'UncollectibleBPP'
  
if (@numRows = 0)
begin

    update hold 
    set Priority = priority + 1
    where priority > 4

    insert into Hold
    ( Id, Description, HoldCode, Name, Priority, ReportingOnly, [Key])
    values (17, null, null, 'Uncollectible BPP', 5, 0, 'UncollectibleBPP')

    update JurisdictionBTotalsBucketPriority
    set DisplayOrderNumber = 15
    where DisplayOrderNumber = 14
      and BTotalsBucketType = 'other'

    update JurisdictionBTotalsBucketPriority
    set DisplayOrderNumber = 16
    where DisplayOrderNumber = 15
      and BTotalsBucketType = 'return'

    update JurisdictionBTotalsBucketPriority
    set DisplayOrderNumber = 17
    where DisplayOrderNumber = 16
      and BTotalsBucketType = 'default'

    insert into JurisdictionBTotalsBucketPriority
    ( Id, BTotalsBucketType, DisplayOrderNumber, Jurisdiction_id )
    select 2000 + ROW_NUMBER() over (order by a.Jurisdiction_id) Id, a.BTotalsBucketType, a.DisplayOrderNumber, a.Jurisdiction_id
    from ( select distinct 'uncollectiblebpp' BTotalsBucketType, 14 DisplayOrderNumber, Jurisdiction_id
           from JurisdictionBTotalsBucketPriority
	      ) a

end
