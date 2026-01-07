create procedure fnDropPrimaryKey
(
    @TableName nvarchar(255) 
)
as
begin 
    declare @name nvarchar(255)


	select @name = primary_keys.name
	from sys.objects primary_keys
	join sys.objects table_names on primary_keys.parent_object_id = table_names.object_id
	where table_names.type = 'U' and primary_keys.type = 'PK' and table_names.name = @TableName


	if @name is not null 
	begin 
		declare @sql nvarchar(4000)
		set @sql = 'alter table '+@TableName+' drop constraint ' + @name
		exec (@sql)
	end

end

