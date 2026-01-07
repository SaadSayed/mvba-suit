create procedure fnDropDefaultConstraint
(
    @TableName nvarchar(255),
	@ColumnName nvarchar(255)
)
as
begin 
    declare @name nvarchar(255)


	select @name = d.name
	from 
		sys.tables t
		join sys.default_constraints d on d.parent_object_id = t.object_id
		join sys.columns c on c.object_id = t.object_id
							  and c.column_id = d.parent_column_id
	where 
		t.name = @TableName
		and c.name = @ColumnName


	if @name is not null 
	begin 
		declare @sql nvarchar(4000)
		set @sql = 'alter table '+@TableName+' drop constraint ' + @name
		exec (@sql)
	end
end