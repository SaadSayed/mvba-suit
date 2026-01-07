declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Case' and column_name='JudgmentType' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table [Case] add
	JudgmentType [nvarchar](255)

 exec('update x
set x.JudgmentType = y.JudgmentType
from [Case] x
  join ( Select a.Case_id,
                Case Document
                  when ''suitjudgment'' then ''judgment''
				  when ''courtcostsjudgment'' then ''courtcostjudgment''
				  when ''takenothingjudgment'' then ''takenothingjudgment''
				end JudgmentType
		 from CaseEvent a
		   join ( Select Case_id, max(EventDate) EventDate
				  from CaseEvent 
				  where Document in (''suitjudgment'', ''courtcostsjudgment'', ''takenothingjudgment'')
				  group by Case_id   ) b
			on a.Case_id = b.Case_id
			and a.EventDate = b.EventDate
		 where a.Document in (''suitjudgment'', ''courtcostsjudgment'', ''takenothingjudgment'')
		) y
  on x.Id = y.Case_id')			
end
