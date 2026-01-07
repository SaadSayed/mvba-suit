declare @numRows int

select @numRows =  COUNT(*)
	from SaleTract st
	  join Tract t
		on st.Tract_id = t.Id
	  left join SaleCase sc
		on t.Case_id = sc.Case_id
		and st.Sale_id = sc.Sale_id
	where sc.Case_id is null
	group by st.Sale_id, t.Case_id
  
if (@numRows > 0)
begin
  
	insert into SaleCase 
		( Id, Sale_id, Case_id, DisplayOrderNumber )
		select 200 + row_number() over (order by a.Sale_id, a.Case_id) Id, 
			   a.Sale_id, a.Case_id,
			   IsNull(ldo.LastDisplayOrderNumber, 0) + 
			   row_number() over (partition by a.Sale_id order by a.Sale_id, a.Case_id) DisplayOrderNumber
		from ( select distinct st.Sale_id, t.Case_id
			   from SaleTract st
				 join Tract t
				   on st.Tract_id = t.Id
				 left join SaleCase sc
				   on t.Case_id = sc.Case_id
				   and st.Sale_id = sc.Sale_id
				 where sc.Case_id is null
			 ) a
		  left join ( select Sale_id, MAX(DisplayOrderNumber) LastDisplayOrderNumber
				 from SaleCase 
				 group by Sale_id
			   ) ldo
		   on a.Sale_id = ldo.Sale_id
end
